using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.Extensions.Logging;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Common;
using StravaSDK.Configuration;
using StravaSDK.OAuth.Models;
using StravaSDK.Serialization;
using StravaSDK.TokenManagement;

namespace StravaSDK.Clients;

/// <summary>
/// HTTP client for Strava API with rate limiting, authentication, and error handling.
/// </summary>
public sealed class StravaHttpClient : IStravaHttpClient
{
    private const string ApiBaseUrl = "https://www.strava.com/api/v3/";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    private readonly HttpClient _httpClient;
    private readonly ILogger<StravaHttpClient> _logger;
    private readonly ITokenManager? _tokenManager;
    private readonly ITokenStore? _tokenStore;
    private readonly IStravaConfiguration? _configuration;
    private RateLimiter? _shortTermRateLimiter;
    private RateLimiter? _longTermRateLimiter;
    private string _temporaryAccessToken = string.Empty;

    /// <summary>
    /// Initializes a new instance of the StravaHttpClient class.
    /// </summary>
    /// <param name="httpClient">The HTTP client to use for requests.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="tokenManager">Optional token manager for automatic token refresh.</param>
    /// <param name="configuration">Optional configuration containing client information.</param>
    public StravaHttpClient(
        HttpClient httpClient,
        ILogger<StravaHttpClient> logger,
        ITokenManager? tokenManager = null,
        IStravaConfiguration? configuration = null)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _tokenManager = tokenManager;
        _configuration = configuration;
    }

    /// <summary>
    /// Initializes a new instance of the StravaHttpClient class with token store.
    /// </summary>
    /// <param name="httpClient">The HTTP client to use for requests.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="tokenManager">Optional token manager for automatic token refresh.</param>
    /// <param name="tokenStore">Optional token store for checking existing tokens.</param>
    /// <param name="configuration">Optional configuration containing client information.</param>
    public StravaHttpClient(
        HttpClient httpClient,
        ILogger<StravaHttpClient> logger,
        ITokenManager? tokenManager,
        ITokenStore? tokenStore,
        IStravaConfiguration? configuration)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _tokenManager = tokenManager;
        _tokenStore = tokenStore;
        _configuration = configuration;
    }

    /// <summary>
    /// Ensures that a valid access token is set before making requests.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private async Task PrepareAuthenticationAsync(CancellationToken cancellationToken = default)
    {
        // If we have a temporary token set, use it (takes precedence)
        if (!string.IsNullOrEmpty(_temporaryAccessToken))
        {
            return;
        }

        // For direct token configuration, set the access token from configuration
        if (_configuration is TokenStravaClientConfiguration tokenConfig &&
            !string.IsNullOrEmpty(tokenConfig.AccessToken))
        {
            // Set the token if it's not already set
            if (_httpClient.DefaultRequestHeaders.Authorization?.Parameter != tokenConfig.AccessToken)
            {
                SetAccessToken(tokenConfig.AccessToken);
            }
        }

        // Automatic token refresh is disabled to prevent hanging issues
        // Use RefreshTokenAsync() method on the client for manual token refresh
    }

    public void SetAccessToken(string accessToken)
    {
        SetAuthorization(accessToken, false);
    }

    public void SetAccessTokenForNextRequest(string accessToken)
    {
        SetAuthorization(accessToken, true);
    }

    /// <summary>
    /// Manually refreshes the access token using the configured refresh token.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new access token.</returns>
    /// <exception cref="InvalidOperationException">Thrown when token refresh is not supported by the current configuration.</exception>
    public async Task<string> RefreshTokenAsync(CancellationToken cancellationToken = default)
    {
        if (_configuration is null)
        {
            throw new InvalidOperationException("Token refresh is not available without a configuration.");
        }

        // Case 1: Direct Token Refresh (using TokenStravaClientConfiguration)
        if (_configuration is TokenStravaClientConfiguration tokenConfig)
        {
            if (string.IsNullOrEmpty(tokenConfig.RefreshToken) ||
                string.IsNullOrEmpty(tokenConfig.ClientId) ||
                string.IsNullOrEmpty(tokenConfig.ClientSecret))
            {
                throw new InvalidOperationException(
                    "To refresh a token using TokenStravaClientConfiguration, the RefreshToken, ClientId, and ClientSecret properties must be set.");
            }

            var url = new StringBuilder("oauth/token");
            url.Append($"?client_id={tokenConfig.ClientId}");
            url.Append($"&client_secret={tokenConfig.ClientSecret}");
            url.Append("&grant_type=refresh_token");
            url.Append($"&refresh_token={tokenConfig.RefreshToken}");

            var response = await PostAsync<object, RefreshTokenResponse>(url.ToString(), null, cancellationToken);

            if (response is null)
            {
                throw new TokenRefreshException("Failed to refresh token: received a null response from the server.");
            }

            // Update the configuration object with the new token details
            tokenConfig.AccessToken = response.AccessToken;
            tokenConfig.RefreshToken = response.RefreshToken;
            tokenConfig.ExpiresAt = response.ExpiresAt;

            // Set the new access token for immediate use
            SetAccessToken(response.AccessToken);
            return response.AccessToken;
        }
        // Case 2: Managed Token Refresh (using ITokenManager)
        else if (_configuration is IOAuth2Configuration { ClientId: not null } oauth2Config)
        {
            if (_tokenManager is null)
            {
                throw new InvalidOperationException(
                    "Token refresh for this configuration requires a TokenManager, which has not been configured.");
            }

            var newToken = await _tokenManager.RefreshTokenAsync(oauth2Config.ClientId, cancellationToken);
            SetAccessToken(newToken);
            return newToken;
        }
        // Case 3: Unsupported configuration
        else
        {
            throw new InvalidOperationException(
                "Token refresh is not supported for this configuration type. Use a configuration that provides a RefreshToken and Client Credentials, or a managed configuration with a TokenManager.");
        }
    }

    public void AddRateLimiter(int requestsPerFifteenMinutes, int requestsPerDay)
    {
        _shortTermRateLimiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
        {
            Window = TimeSpan.FromMinutes(15),
            PermitLimit = requestsPerFifteenMinutes,
            QueueLimit = Math.Min(requestsPerFifteenMinutes, 100) // Reasonable queue limit
        });

        _longTermRateLimiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
        {
            Window = TimeSpan.FromDays(1),
            PermitLimit = requestsPerDay,
            QueueLimit = Math.Min(requestsPerDay / 10, 1000) // Reasonable queue limit
        });
    }

    public async Task<TResult?> GetAsync<TResult>(string path, CancellationToken cancellationToken = default)
    {
        using var response = await InternalGetAsync(GetUrl(path), cancellationToken);

        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return default;
        }

        return await ReadFromJsonAsyncHelper<TResult>(response.Content, cancellationToken).ConfigureAwait(false);
    }

    public async Task<Stream> GetStreamAsync(string path, CancellationToken cancellationToken = default)
    {
        var response = await InternalGetAsync(GetUrl(path), cancellationToken);

        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            response.Dispose();
            return Stream.Null;
        }

        var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        return new HttpResponseStream(response, contentStream);
    }

    public Task<HttpResponseMessage> PostAsync(string path, CancellationToken cancellationToken = default)
    {
        return InternalPostAsync(GetUrl(path), (object?)null, cancellationToken);
    }

    public Task<HttpResponseMessage> PostAsync<TValue>(string path, TValue? value,
        CancellationToken cancellationToken = default)
    {
        return InternalPostAsync(GetUrl(path), value, cancellationToken);
    }

    public Task<TResult?> PostAsync<TResult>(string path, CancellationToken cancellationToken = default)
    {
        return PostAsync<object, TResult>(path, null, cancellationToken);
    }

    public async Task<TResult?> PostAsync<TValue, TResult>(string path, TValue? value,
        CancellationToken cancellationToken = default)
    {
        using var response = await InternalPostAsync(GetUrl(path), value, cancellationToken);

        return await ReadFromJsonAsyncHelper<TResult>(response.Content, cancellationToken);
    }

    public async Task<TResult?> PutAsync<TValue, TResult>(string path, TValue? value,
        CancellationToken cancellationToken = default)
    {
        using var response = await InternalPutAsync(GetUrl(path), value, cancellationToken);

        return await ReadFromJsonAsyncHelper<TResult>(response.Content, cancellationToken);
    }

    public async Task<TResult?> PostAsync<TResult>(string path, HttpContent content,
        CancellationToken cancellationToken = default)
    {
        using var response = await InternalPostAsync(GetUrl(path), content, cancellationToken);

        return await ReadFromJsonAsyncHelper<TResult>(response.Content, cancellationToken);
    }

    public async Task DeleteAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await InternalDeleteAsync(GetUrl(url), cancellationToken);
    }

    private async Task<HttpResponseMessage> InternalGetAsync(string url, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("GET {url}", url);

        await PrepareAuthenticationAsync(cancellationToken);

        RateLimitLease? shortTermLease = null;
        RateLimitLease? longTermLease = null;

        if (_shortTermRateLimiter is not null && _longTermRateLimiter is not null)
        {
            shortTermLease = await _shortTermRateLimiter.AcquireAsync(1, cancellationToken);
            longTermLease = await _longTermRateLimiter.AcquireAsync(1, cancellationToken);

            if (!shortTermLease.IsAcquired || !longTermLease.IsAcquired)
            {
                shortTermLease.Dispose();
                longTermLease.Dispose();

                throw new StravaRateLimitExceededException();
            }
        }

        try
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);

            if (!string.IsNullOrEmpty(_temporaryAccessToken))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _temporaryAccessToken);

                _temporaryAccessToken = string.Empty;
            }

            var response = _httpClient.SendAsync(requestMessage, cancellationToken);
            var responseMessage = await response.ConfigureAwait(false);

            await ThrowIfFaultAsync(responseMessage, cancellationToken);

            return responseMessage;
        }
        finally
        {
            shortTermLease?.Dispose();
            longTermLease?.Dispose();
        }
    }

    private async Task<HttpResponseMessage> InternalPostAsync<TValue>(string url, TValue? value,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("POST {url}", url);

        await PrepareAuthenticationAsync(cancellationToken);

        RateLimitLease? shortTermLease = null;
        RateLimitLease? longTermLease = null;

        if (_shortTermRateLimiter is not null && _longTermRateLimiter is not null)
        {
            shortTermLease = await _shortTermRateLimiter.AcquireAsync(1, cancellationToken);
            longTermLease = await _longTermRateLimiter.AcquireAsync(1, cancellationToken);

            if (!shortTermLease.IsAcquired || !longTermLease.IsAcquired)
            {
                shortTermLease.Dispose();
                longTermLease.Dispose();

                throw new StravaRateLimitExceededException();
            }
        }

        try
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = value != null
                    ? JsonContent.Create(value, mediaType: null, JsonOptions)
                    : null
            };

            if (!string.IsNullOrEmpty(_temporaryAccessToken))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _temporaryAccessToken);

                _temporaryAccessToken = string.Empty;
            }

            var response = _httpClient.SendAsync(requestMessage, cancellationToken);
            var responseMessage = await response.ConfigureAwait(false);

            await ThrowIfFaultAsync(responseMessage, cancellationToken);

            return responseMessage;
        }
        finally
        {
            shortTermLease?.Dispose();
            longTermLease?.Dispose();
        }
    }

    private async Task<HttpResponseMessage> InternalPostAsync(string url, HttpContent content,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("POST {url}", url);

        await PrepareAuthenticationAsync(cancellationToken);

        RateLimitLease? shortTermLease = null;
        RateLimitLease? longTermLease = null;

        if (_shortTermRateLimiter is not null && _longTermRateLimiter is not null)
        {
            shortTermLease = await _shortTermRateLimiter.AcquireAsync(1, cancellationToken);
            longTermLease = await _longTermRateLimiter.AcquireAsync(1, cancellationToken);

            if (!shortTermLease.IsAcquired || !longTermLease.IsAcquired)
            {
                shortTermLease.Dispose();
                longTermLease.Dispose();

                throw new StravaRateLimitExceededException();
            }
        }

        try
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = content
            };

            if (!string.IsNullOrEmpty(_temporaryAccessToken))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _temporaryAccessToken);

                _temporaryAccessToken = string.Empty;
            }

            var response = _httpClient.SendAsync(requestMessage, cancellationToken);
            var responseMessage = await response.ConfigureAwait(false);

            await ThrowIfFaultAsync(responseMessage, cancellationToken);

            return responseMessage;
        }
        finally
        {
            shortTermLease?.Dispose();
            longTermLease?.Dispose();
        }
    }

    private async Task<HttpResponseMessage> InternalPutAsync<TValue>(string url, TValue? value,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("PUT {url}", url);

        await PrepareAuthenticationAsync(cancellationToken);

        RateLimitLease? shortTermLease = null;
        RateLimitLease? longTermLease = null;

        if (_shortTermRateLimiter is not null && _longTermRateLimiter is not null)
        {
            shortTermLease = await _shortTermRateLimiter.AcquireAsync(1, cancellationToken);
            longTermLease = await _longTermRateLimiter.AcquireAsync(1, cancellationToken);

            if (!shortTermLease.IsAcquired || !longTermLease.IsAcquired)
            {
                shortTermLease.Dispose();
                longTermLease.Dispose();

                throw new StravaRateLimitExceededException();
            }
        }

        try
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = value != null
                    ? JsonContent.Create(value, mediaType: null, JsonOptions)
                    : null
            };

            if (!string.IsNullOrEmpty(_temporaryAccessToken))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _temporaryAccessToken);

                _temporaryAccessToken = string.Empty;
            }

            var response = _httpClient.SendAsync(requestMessage, cancellationToken);
            var responseMessage = await response.ConfigureAwait(false);

            await ThrowIfFaultAsync(responseMessage, cancellationToken);

            return responseMessage;
        }
        finally
        {
            shortTermLease?.Dispose();
            longTermLease?.Dispose();
        }
    }

    private async Task<HttpResponseMessage> InternalDeleteAsync(string url,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("DELETE {url}", url);

        await PrepareAuthenticationAsync(cancellationToken);

        RateLimitLease? shortTermLease = null;
        RateLimitLease? longTermLease = null;

        if (_shortTermRateLimiter is not null && _longTermRateLimiter is not null)
        {
            shortTermLease = await _shortTermRateLimiter.AcquireAsync(1, cancellationToken);
            longTermLease = await _longTermRateLimiter.AcquireAsync(1, cancellationToken);

            if (!shortTermLease.IsAcquired || !longTermLease.IsAcquired)
            {
                shortTermLease.Dispose();
                longTermLease.Dispose();

                throw new StravaRateLimitExceededException();
            }
        }

        try
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Delete, url);

            if (!string.IsNullOrEmpty(_temporaryAccessToken))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _temporaryAccessToken);

                _temporaryAccessToken = string.Empty;
            }

            var response = _httpClient.SendAsync(requestMessage, cancellationToken);
            var responseMessage = await response.ConfigureAwait(false);

            await ThrowIfFaultAsync(responseMessage, cancellationToken);

            return responseMessage;
        }
        finally
        {
            shortTermLease?.Dispose();
            longTermLease?.Dispose();
        }
    }

    private async Task ThrowIfFaultAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        Fault? fault = null;
        try
        {
            fault = await ReadFromJsonAsyncHelper<Fault>(response.Content, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to parse error response for status {StatusCode}", response.StatusCode);
        }

        Exception exception = response.StatusCode switch
        {
            HttpStatusCode.BadRequest => new StravaBadRequestException(fault),
            HttpStatusCode.Unauthorized => new StravaUnauthorizedException(fault),
            HttpStatusCode.Forbidden => new StravaForbiddenException(fault),
            HttpStatusCode.NotFound => new StravaNotFoundException(fault),
            HttpStatusCode.RequestEntityTooLarge => new StravaPayloadTooLargeException(fault),
            HttpStatusCode.TooManyRequests => new StravaRateLimitExceededException(),
            HttpStatusCode.InternalServerError => new StravaServerException(fault),
            HttpStatusCode.ServiceUnavailable => new StravaServiceUnavailableException(fault),
            _ => new StravaHttpErrorException(response.StatusCode, fault)
        };

        _logger.LogError("HTTP error {StatusCode}: {Message}", response.StatusCode, exception.Message);
        throw exception;
    }

    private static string GetUrl(string path)
    {
        return path.StartsWith("https://www.strava.com") ? path : $"{ApiBaseUrl}{path}";
    }

    private static Task<T?> ReadFromJsonAsyncHelper<T>(HttpContent content, CancellationToken cancellationToken)
    {
        return ReadFromJsonAsyncHelperCore<T>(content, cancellationToken);
    }

    private static async Task<T?> ReadFromJsonAsyncHelperCore<T>(
        HttpContent content,
        CancellationToken cancellationToken)
    {
        var json = await content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch (JsonException ex)
        {
            var value = JsonPathValueExtractor.TryGetValue(json, ex.Path);
            var message = value is not null
                ? $"Failed to deserialize {typeof(T).Name} at {ex.Path}: JSON value was '{value}'."
                : $"Failed to deserialize {typeof(T).Name} at {ex.Path}.";

            throw new JsonException(message, ex);
        }
    }

    private void SetAuthorization(string accessToken, bool temporary)
    {
        if (temporary)
        {
            _temporaryAccessToken = accessToken;
        }
        else
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }
    }
    
    public void Dispose()
    {
        DisposeAsync().AsTask().GetAwaiter().GetResult();
    }

    public async ValueTask DisposeAsync()
    {
        if (_shortTermRateLimiter is not null)
        {
            await _shortTermRateLimiter.DisposeAsync();
        }

        if (_longTermRateLimiter is not null)
        {
            await _longTermRateLimiter.DisposeAsync();
        }

        _httpClient.Dispose();
    }
}