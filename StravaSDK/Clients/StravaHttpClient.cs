using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.RateLimiting;
using Microsoft.Extensions.Logging;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Configuration;
using StravaSDK.Serialization;
using StravaSDK.Telemetry;
using StravaSDK.TokenManagement;

namespace StravaSDK.Clients;

/// <summary>
/// HTTP client for Strava API with rate limiting, authentication, and error handling.
/// </summary>
/// <remarks>
/// <para>
/// Responses are deserialized leniently: a property whose value cannot be converted is dropped
/// and a warning is logged, while the remainder of the payload is still returned.
/// </para>
/// <para>
/// Access tokens are resolved per request in this order: a token set with
/// <see cref="SetAccessTokenForNextRequest"/>, a token set with <see cref="SetAccessToken"/>,
/// an <c>Authorization</c> header already present on the underlying <see cref="HttpClient"/>,
/// a token obtained from the configured token manager (for OAuth2 configurations), and finally
/// the static token of a <see cref="TokenStravaClientConfiguration"/>.
/// Absolute request URLs are only accepted for the configured API host or <c>www.strava.com</c>.
/// </para>
/// </remarks>
public sealed class StravaHttpClient : IStravaHttpClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<StravaHttpClient> _logger;
    private readonly ITokenManager? _tokenManager;
    private readonly ITokenStore? _tokenStore;
    private readonly IStravaConfiguration? _configuration;
    private readonly string _apiBaseUrl;
    private readonly Uri _apiBaseUri;
    private RateLimiter? _shortTermRateLimiter;
    private RateLimiter? _longTermRateLimiter;
    private string _temporaryAccessToken = string.Empty;
    private string? _explicitAccessToken;

    /// <summary>
    /// Initializes a new instance of the <see cref="StravaHttpClient"/> class without a token store.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to send requests.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="tokenManager">Optional token manager used to obtain access tokens for OAuth2 configurations.</param>
    /// <param name="configuration">Optional client configuration; supplies the API base URL and authentication source.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="httpClient"/> or <paramref name="logger"/> is <c>null</c>.</exception>
    public StravaHttpClient(
        HttpClient httpClient,
        ILogger<StravaHttpClient> logger,
        ITokenManager? tokenManager = null,
        IStravaConfiguration? configuration = null)
        : this(httpClient, logger, tokenManager, null, configuration)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StravaHttpClient"/> class.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to send requests.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="tokenManager">Optional token manager used to obtain and refresh access tokens.</param>
    /// <param name="tokenStore">Optional token store kept in sync with the token manager for managed configurations.</param>
    /// <param name="configuration">Optional client configuration; supplies the API base URL and authentication source.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="httpClient"/> or <paramref name="logger"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when the configured API base URL is not an absolute HTTP or HTTPS URL.</exception>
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
        _apiBaseUrl = NormalizeApiBaseUrl(configuration?.ApiBaseUrl);
        _apiBaseUri = new Uri(_apiBaseUrl);
    }

    private async Task<string?> ResolveAccessTokenAsync(CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(_temporaryAccessToken))
        {
            return null;
        }

        if (!string.IsNullOrEmpty(_explicitAccessToken))
        {
            return _explicitAccessToken;
        }

        if (_httpClient.DefaultRequestHeaders.Authorization?.Parameter is { Length: > 0 })
        {
            // An Authorization header supplied outside this client takes precedence.
            return null;
        }

        if (_configuration is IOAuth2Configuration { ClientId: not null } oauth2Config &&
            _tokenManager is not null)
        {
            if (_configuration is ManagedStravaClientConfiguration managedConfig && _tokenStore is not null)
            {
                await TokenStoreSeeder.EnsureSeededAsync(managedConfig, _tokenStore, cancellationToken)
                    .ConfigureAwait(false);
            }

            var accessToken = await _tokenManager
                .GetValidAccessTokenAsync(oauth2Config.ClientId, cancellationToken)
                .ConfigureAwait(false);

            if (_configuration is ManagedStravaClientConfiguration managed &&
                _tokenStore is not null)
            {
                await TokenConfigSynchronizer.SyncFromStoreAsync(managed, _tokenStore, cancellationToken)
                    .ConfigureAwait(false);
            }

            return accessToken;
        }

        if (_configuration is TokenStravaClientConfiguration tokenConfig &&
            !string.IsNullOrEmpty(tokenConfig.AccessToken))
        {
            return tokenConfig.AccessToken;
        }

        return null;
    }

    /// <inheritdoc />
    public void SetAccessToken(string accessToken) => _explicitAccessToken = accessToken;

    /// <inheritdoc />
    public void SetAccessTokenForNextRequest(string accessToken) => _temporaryAccessToken = accessToken;

    /// <inheritdoc />
    public async Task<string> RefreshTokenAsync(CancellationToken cancellationToken = default)
    {
        if (_configuration is null)
        {
            throw new InvalidOperationException("Token refresh is not available without a configuration.");
        }

        if (_configuration is not IOAuth2Configuration { ClientId: not null } oauth2Config)
        {
            throw new InvalidOperationException(
                "Token refresh is not supported for this configuration type. Use a managed configuration with a TokenManager.");
        }

        if (_tokenManager is null)
        {
            throw new InvalidOperationException(
                "Token refresh for this configuration requires a TokenManager, which has not been configured.");
        }

        StravaTelemetry.TokenRefresh.Add(1);

        if (_configuration is ManagedStravaClientConfiguration managedConfig && _tokenStore is not null)
        {
            await TokenStoreSeeder.EnsureSeededAsync(managedConfig, _tokenStore, cancellationToken)
                .ConfigureAwait(false);
        }

        var newToken = await _tokenManager.RefreshTokenAsync(oauth2Config.ClientId, cancellationToken)
            .ConfigureAwait(false);

        if (_configuration is ManagedStravaClientConfiguration managed && _tokenStore is not null)
        {
            await TokenConfigSynchronizer.SyncFromStoreAsync(managed, _tokenStore, cancellationToken)
                .ConfigureAwait(false);
        }

        if (_explicitAccessToken is not null)
        {
            _explicitAccessToken = newToken;
        }

        return newToken;
    }

    /// <inheritdoc />
    public void AddRateLimiter(int requestsPerFifteenMinutes, int requestsPerDay)
    {
        _shortTermRateLimiter?.Dispose();
        _longTermRateLimiter?.Dispose();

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

    /// <inheritdoc />
    public async Task<TResult?> GetAsync<TResult>(string path, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Get, GetUrl(path), null, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return default;
        }

        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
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

    /// <inheritdoc />
    public Task<HttpResponseMessage> PostAsync(string path, CancellationToken cancellationToken = default) =>
        SendAsync(HttpMethod.Post, GetUrl(path), null, cancellationToken);

    /// <inheritdoc />
    public Task<HttpResponseMessage> PostAsync<TValue>(string path, TValue? value, CancellationToken cancellationToken = default)
    {
        HttpContent? content = value is not null
            ? JsonContent.Create(value, mediaType: null, StravaJsonOptions.Default)
            : null;
        return SendAsync(HttpMethod.Post, GetUrl(path), content, cancellationToken);
    }

    /// <inheritdoc />
    public Task<TResult?> PostAsync<TResult>(string path, CancellationToken cancellationToken = default) =>
        PostAsync<object, TResult>(path, null, cancellationToken);

    /// <inheritdoc />
    public async Task<TResult?> PostAsync<TValue, TResult>(string path, TValue? value, CancellationToken cancellationToken = default)
    {
        using var response = await PostAsync(path, value, cancellationToken);
        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TResult?> PutAsync<TValue, TResult>(string path, TValue? value, CancellationToken cancellationToken = default)
    {
        HttpContent? content = value is not null
            ? JsonContent.Create(value, mediaType: null, StravaJsonOptions.Default)
            : null;
        using var response = await SendAsync(HttpMethod.Put, GetUrl(path), content, cancellationToken);
        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TResult?> PutAsync<TResult>(string path, HttpContent content, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Put, GetUrl(path), content, cancellationToken);
        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TResult?> PostAsync<TResult>(string path, HttpContent content, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Post, GetUrl(path), content, cancellationToken);
        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken);
    }

    /// <inheritdoc />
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

        var accessToken = await ResolveAccessTokenAsync(cancellationToken).ConfigureAwait(false);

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
            else if (!string.IsNullOrEmpty(accessToken))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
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

    private string GetUrl(string path)
    {
        if (!Uri.TryCreate(path, UriKind.Absolute, out var uri))
        {
            return $"{_apiBaseUrl}{path}";
        }

        // Never send the bearer token to an unexpected host.
        if (uri.Host.Equals(_apiBaseUri.Host, StringComparison.OrdinalIgnoreCase) ||
            uri.Host.Equals("www.strava.com", StringComparison.OrdinalIgnoreCase))
        {
            return path;
        }

        throw new ArgumentException(
            $"Absolute URLs must target '{_apiBaseUri.Host}' or 'www.strava.com'.",
            nameof(path));
    }

    private string GetTelemetryPath(string url) =>
        url.StartsWith(_apiBaseUrl, StringComparison.OrdinalIgnoreCase) ? url[_apiBaseUrl.Length..] : url;

    /// <summary>
    /// Returns the default API base URL when no value is supplied, or validates and appends a
    /// trailing slash to an absolute HTTP or HTTPS URL.
    /// </summary>
    /// <param name="apiBaseUrl">The configured base URL, or <c>null</c> or whitespace to use the default.</param>
    /// <returns>The normalized base URL.</returns>
    /// <exception cref="ArgumentException">Thrown when the value is not an absolute HTTP or HTTPS URL.</exception>
    internal static string NormalizeApiBaseUrl(string? apiBaseUrl)
    {
        if (string.IsNullOrWhiteSpace(apiBaseUrl))
        {
            return StravaClientConfiguration.DefaultApiBaseUrl;
        }

        if (!Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("The API base URL must be an absolute HTTP or HTTPS URL.", nameof(apiBaseUrl));
        }

        return apiBaseUrl.EndsWith('/') ? apiBaseUrl : $"{apiBaseUrl}/";
    }

    private async Task<T?> ReadFromJsonAsync<T>(HttpContent content, CancellationToken cancellationToken)
    {
        var json = await content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        if (string.IsNullOrWhiteSpace(json))
        {
            return default;
        }

        return ResilientJsonDeserializer.Deserialize<T>(json, StravaJsonOptions.Default, _logger);
    }

    /// <inheritdoc />
    public void Dispose() => DisposeAsync().AsTask().GetAwaiter().GetResult();

    /// <inheritdoc />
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
