using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.RateLimiting;
using Microsoft.Extensions.Logging;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Configuration;
using StravaSDK.OAuth.Models;
using StravaSDK.Serialization;
using StravaSDK.Telemetry;
using StravaSDK.TokenManagement;

namespace StravaSDK.Clients;

/// <summary>
/// HTTP client for Strava API with rate limiting, authentication, and error handling.
/// </summary>
public sealed class StravaHttpClient : IStravaHttpClient
{
    private const string ApiBaseUrl = "https://www.strava.com/api/v3/";

    private readonly HttpClient _httpClient;
    private readonly ILogger<StravaHttpClient> _logger;
    private readonly ITokenManager? _tokenManager;
    private readonly IStravaConfiguration? _configuration;
    private RateLimiter? _shortTermRateLimiter;
    private RateLimiter? _longTermRateLimiter;
    private string _temporaryAccessToken = string.Empty;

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
        _ = tokenStore;
        _configuration = configuration;
    }

    private void PrepareAuthentication()
    {
        if (!string.IsNullOrEmpty(_temporaryAccessToken))
        {
            return;
        }

        if (_configuration is TokenStravaClientConfiguration tokenConfig &&
            !string.IsNullOrEmpty(tokenConfig.AccessToken) &&
            _httpClient.DefaultRequestHeaders.Authorization?.Parameter != tokenConfig.AccessToken)
        {
            SetAccessToken(tokenConfig.AccessToken);
        }
    }

    public void SetAccessToken(string accessToken) => SetAuthorization(accessToken, false);

    public void SetAccessTokenForNextRequest(string accessToken) => SetAuthorization(accessToken, true);

    public async Task<string> RefreshTokenAsync(CancellationToken cancellationToken = default)
    {
        if (_configuration is null)
        {
            throw new InvalidOperationException("Token refresh is not available without a configuration.");
        }

        StravaTelemetry.TokenRefresh.Add(1);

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

            tokenConfig.AccessToken = response.AccessToken;
            tokenConfig.RefreshToken = response.RefreshToken;
            tokenConfig.ExpiresAt = response.ExpiresAt;

            SetAccessToken(response.AccessToken);
            return response.AccessToken;
        }

        if (_configuration is IOAuth2Configuration { ClientId: not null } oauth2Config)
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

        throw new InvalidOperationException(
            "Token refresh is not supported for this configuration type. Use a configuration that provides a RefreshToken and Client Credentials, or a managed configuration with a TokenManager.");
    }

    public void AddRateLimiter(int requestsPerFifteenMinutes, int requestsPerDay)
    {
        _shortTermRateLimiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
        {
            Window = TimeSpan.FromMinutes(15),
            PermitLimit = requestsPerFifteenMinutes,
            QueueLimit = 0
        });

        _longTermRateLimiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
        {
            Window = TimeSpan.FromDays(1),
            PermitLimit = requestsPerDay,
            QueueLimit = 0
        });
    }

    public async Task<TResult?> GetAsync<TResult>(string path, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Get, GetUrl(path), null, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return default;
        }

        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken).ConfigureAwait(false);
    }

    public async Task<Stream> GetStreamAsync(string path, CancellationToken cancellationToken = default)
    {
        var response = await SendAsync(HttpMethod.Get, GetUrl(path), null, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            response.Dispose();
            return Stream.Null;
        }

        var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        return new HttpResponseStream(response, contentStream);
    }

    public Task<HttpResponseMessage> PostAsync(string path, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Post, GetUrl(path), null, cancellationToken);

    public Task<HttpResponseMessage> PostAsync<TValue>(string path, TValue? value, CancellationToken cancellationToken = default)
    {
        HttpContent? content = value is not null
            ? JsonContent.Create(value, mediaType: null, StravaJsonOptions.Default)
            : null;
        return SendAsync(HttpMethod.Post, GetUrl(path), content, cancellationToken);
    }

    public Task<TResult?> PostAsync<TResult>(string path, CancellationToken cancellationToken = default) =>
        PostAsync<object, TResult>(path, null, cancellationToken);

    public async Task<TResult?> PostAsync<TValue, TResult>(string path, TValue? value, CancellationToken cancellationToken = default)
    {
        using var response = await PostAsync(path, value, cancellationToken);
        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken);
    }

    public async Task<TResult?> PutAsync<TValue, TResult>(string path, TValue? value, CancellationToken cancellationToken = default)
    {
        HttpContent? content = value is not null
            ? JsonContent.Create(value, mediaType: null, StravaJsonOptions.Default)
            : null;
        using var response = await SendAsync(HttpMethod.Put, GetUrl(path), content, cancellationToken);
        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken);
    }

    public async Task<TResult?> PostAsync<TResult>(string path, HttpContent content, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Post, GetUrl(path), content, cancellationToken);
        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken);
    }

    public async Task DeleteAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Delete, GetUrl(url), null, cancellationToken);
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string url,
        HttpContent? content,
        CancellationToken cancellationToken)
    {
        using var activity = StravaTelemetry.ActivitySource.StartActivity("strava.http", ActivityKind.Client);
        activity?.SetTag("http.request.method", method.Method);
        activity?.SetTag("url.path", GetTelemetryPath(url));

        _logger.LogDebug("{Method} {Url}", method, HttpUrlHelper.SanitizeForLogging(url));

        PrepareAuthentication();

        RateLimitLease? shortTermLease = null;
        RateLimitLease? longTermLease = null;

        if (_shortTermRateLimiter is not null && _longTermRateLimiter is not null)
        {
            shortTermLease = await _shortTermRateLimiter.AcquireAsync(1, cancellationToken).ConfigureAwait(false);
            longTermLease = await _longTermRateLimiter.AcquireAsync(1, cancellationToken).ConfigureAwait(false);

            if (!shortTermLease.IsAcquired || !longTermLease.IsAcquired)
            {
                shortTermLease.Dispose();
                longTermLease.Dispose();
                StravaTelemetry.RateLimitExceeded.Add(1);
                throw new StravaRateLimitExceededException(isClientSideThrottled: true);
            }
        }

        try
        {
            using var requestMessage = new HttpRequestMessage(method, url) { Content = content };

            if (!string.IsNullOrEmpty(_temporaryAccessToken))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _temporaryAccessToken);
                _temporaryAccessToken = string.Empty;
            }

            HttpResponseMessage responseMessage;
            try
            {
                responseMessage = await _httpClient.SendAsync(requestMessage, cancellationToken).ConfigureAwait(false);
            }
            catch
            {
                activity?.SetStatus(ActivityStatusCode.Error);
                throw;
            }

            StravaTelemetry.HttpRequests.Add(1);
            activity?.SetTag("http.response.status_code", (int)responseMessage.StatusCode);

            try
            {
                await StravaHttpResponseHandler.ThrowIfFaultAsync(responseMessage, _logger, cancellationToken)
                    .ConfigureAwait(false);
                activity?.SetStatus(ActivityStatusCode.Ok);
                return responseMessage;
            }
            catch
            {
                activity?.SetStatus(ActivityStatusCode.Error);
                responseMessage.Dispose();
                throw;
            }
        }
        finally
        {
            shortTermLease?.Dispose();
            longTermLease?.Dispose();
        }
    }

    private static string GetUrl(string path) =>
        path.StartsWith("https://www.strava.com", StringComparison.OrdinalIgnoreCase) ? path : $"{ApiBaseUrl}{path}";

    private static string GetTelemetryPath(string url)
    {
        const string prefix = ApiBaseUrl;
        return url.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ? url[prefix.Length..] : url;
    }

    private static string SanitizeUrlForLogging(string url)
    {
        var queryIndex = url.IndexOf('?', StringComparison.Ordinal);
        return queryIndex >= 0 ? url[..queryIndex] + "?..." : url;
    }

    private static async Task<T?> ReadFromJsonAsync<T>(HttpContent content, CancellationToken cancellationToken)
    {
        try
        {
            return await content.ReadFromJsonAsync<T>(StravaJsonOptions.Default, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (JsonException ex)
        {
            throw new JsonException($"Failed to deserialize {typeof(T).Name} at {ex.Path}.", ex);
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

    public void Dispose() => DisposeAsync().AsTask().GetAwaiter().GetResult();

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
    }
}
