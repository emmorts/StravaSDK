using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.RateLimiting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using StravaSDK.Clients.Exceptions;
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
/// Access tokens are resolved per request in this order: an explicit token bound via
/// <see cref="IStravaClient.WithAccessToken"/>, a token key bound via
/// <see cref="IStravaClient.WithTokenKey"/>, an <c>Authorization</c> header already present on
/// the underlying <see cref="HttpClient"/>, a token obtained from <see cref="ITokenManager"/> for
/// OAuth configurations, and finally <see cref="StravaClientOptions.AccessToken"/>.
/// Absolute request URLs are only accepted for the configured API host or <c>www.strava.com</c>.
/// </para>
/// </remarks>
public sealed class StravaHttpClient : IStravaHttpClient
{
    private readonly StravaHttpTransport _transport;
    private readonly StravaAuthContext _authContext;
    private readonly bool _ownsTransport;

    /// <summary>
    /// Initializes a new instance of the <see cref="StravaHttpClient"/> class with a caller-supplied <see cref="HttpClient"/>.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to send requests.</param>
    /// <param name="logger">Optional logger; defaults to <see cref="NullLogger{StravaHttpClient}.Instance"/>.</param>
    /// <param name="tokenManager">Optional token manager used to obtain and refresh access tokens.</param>
    /// <param name="tokenStore">Optional token store kept in sync with the token manager.</param>
    /// <param name="options">Optional client options; supplies the API base URL, rate limits, and authentication source.</param>
    /// <param name="rateLimitState">Optional rate-limit state updated from Strava response headers.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="httpClient"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when the configured API base URL is not an absolute HTTP or HTTPS URL.</exception>
    public StravaHttpClient(
        HttpClient httpClient,
        ILogger<StravaHttpClient>? logger = null,
        ITokenManager? tokenManager = null,
        ITokenStore? tokenStore = null,
        StravaClientOptions? options = null,
        RateLimitState? rateLimitState = null)
        : this(
            new StravaHttpTransport(
                () => httpClient ?? throw new ArgumentNullException(nameof(httpClient)),
                ownsHttpClient: false,
                ownedHttpClient: null,
                logger ?? NullLogger<StravaHttpClient>.Instance,
                tokenManager,
                tokenStore,
                options,
                rateLimitState),
            default,
            ownsTransport: true)
    {
    }

    internal StravaHttpClient(
        Func<HttpClient> httpClientFactory,
        bool ownsHttpClient,
        HttpClient? ownedHttpClient,
        ILogger<StravaHttpClient> logger,
        ITokenManager? tokenManager,
        ITokenStore? tokenStore,
        StravaClientOptions? options,
        RateLimitState? rateLimitState = null)
        : this(
            new StravaHttpTransport(
                httpClientFactory,
                ownsHttpClient,
                ownedHttpClient,
                logger,
                tokenManager,
                tokenStore,
                options,
                rateLimitState),
            default,
            ownsTransport: true)
    {
    }

    private StravaHttpClient(StravaHttpTransport transport, StravaAuthContext authContext, bool ownsTransport)
    {
        _transport = transport;
        _authContext = authContext;
        _ownsTransport = ownsTransport;
    }

    internal StravaHttpClient WithAuthContext(StravaAuthContext authContext) =>
        new(_transport, authContext, ownsTransport: false);

    /// <inheritdoc />
    public async Task<TResult?> GetAsync<TResult>(string path, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(
            HttpMethod.Get,
            GetUrl(path),
            null,
            HttpCompletionOption.ResponseContentRead,
            cancellationToken).ConfigureAwait(false);

        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return default;
        }

        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<string> GetStringAsync(string path, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(
            HttpMethod.Get,
            GetUrl(path),
            null,
            HttpCompletionOption.ResponseContentRead,
            cancellationToken).ConfigureAwait(false);

        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return string.Empty;
        }

        return await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<Stream> GetStreamAsync(string path, CancellationToken cancellationToken = default)
    {
        var response = await SendAsync(
            HttpMethod.Get,
            GetUrl(path),
            null,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken).ConfigureAwait(false);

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
        SendAsync(HttpMethod.Post, GetUrl(path), null, HttpCompletionOption.ResponseContentRead, cancellationToken);

    /// <inheritdoc />
    public Task<HttpResponseMessage> PostAsync<TValue>(string path, TValue? value, CancellationToken cancellationToken = default)
    {
        HttpContent? content = value is not null
            ? JsonContent.Create(value, mediaType: null, StravaJsonOptions.Default)
            : null;
        return SendAsync(HttpMethod.Post, GetUrl(path), content, HttpCompletionOption.ResponseContentRead, cancellationToken);
    }

    /// <inheritdoc />
    public Task<TResult?> PostAsync<TResult>(string path, CancellationToken cancellationToken = default) =>
        PostAsync<object, TResult>(path, null, cancellationToken);

    /// <inheritdoc />
    public async Task<TResult?> PostAsync<TValue, TResult>(string path, TValue? value, CancellationToken cancellationToken = default)
    {
        using var response = await PostAsync(path, value, cancellationToken).ConfigureAwait(false);
        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TResult?> PutAsync<TValue, TResult>(string path, TValue? value, CancellationToken cancellationToken = default)
    {
        HttpContent? content = value is not null
            ? JsonContent.Create(value, mediaType: null, StravaJsonOptions.Default)
            : null;
        using var response = await SendAsync(
            HttpMethod.Put,
            GetUrl(path),
            content,
            HttpCompletionOption.ResponseContentRead,
            cancellationToken).ConfigureAwait(false);
        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TResult?> PutAsync<TResult>(string path, HttpContent content, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(
            HttpMethod.Put,
            GetUrl(path),
            content,
            HttpCompletionOption.ResponseContentRead,
            cancellationToken).ConfigureAwait(false);
        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TResult?> PostAsync<TResult>(string path, HttpContent content, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(
            HttpMethod.Post,
            GetUrl(path),
            content,
            HttpCompletionOption.ResponseContentRead,
            cancellationToken).ConfigureAwait(false);
        return await ReadFromJsonAsync<TResult>(response.Content, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(
            HttpMethod.Delete,
            GetUrl(url),
            null,
            HttpCompletionOption.ResponseContentRead,
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string url,
        HttpContent? content,
        HttpCompletionOption completionOption,
        CancellationToken cancellationToken)
    {
        using var activity = StravaTelemetry.ActivitySource.StartActivity("strava.http", ActivityKind.Client);
        activity?.SetTag("http.request.method", method.Method);
        activity?.SetTag("url.path", _transport.GetTelemetryPath(url));

        if (_transport.Logger.IsEnabled(LogLevel.Debug))
        {
            StravaLog.HttpRequest(_transport.Logger, method, HttpUrlHelper.SanitizeForLogging(url));
        }

        var httpClient = _transport.GetHttpClient();
        var accessToken = await _transport.ResolveAccessTokenAsync(_authContext, httpClient, cancellationToken).ConfigureAwait(false);

        using var rateLimitLease = _transport.RateLimiter is not null
            ? await _transport.RateLimiter.AcquireAsync(1, cancellationToken).ConfigureAwait(false)
            : null;

        if (rateLimitLease is { IsAcquired: false })
        {
            StravaTelemetry.RateLimitExceeded.Add(1);
            throw new StravaRateLimitExceededException(isClientSideThrottled: true);
        }

        using var requestMessage = new HttpRequestMessage(method, url) { Content = content };

        if (!string.IsNullOrEmpty(accessToken))
        {
            requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }

        HttpResponseMessage responseMessage;
        try
        {
            responseMessage = await httpClient.SendAsync(requestMessage, completionOption, cancellationToken).ConfigureAwait(false);
        }
        catch
        {
            activity?.SetStatus(ActivityStatusCode.Error);
            throw;
        }

        StravaTelemetry.HttpRequests.Add(1);
        activity?.SetTag("http.response.status_code", (int)responseMessage.StatusCode);
        _transport.RateLimitState?.UpdateFromHeaders(responseMessage.Headers);

        try
        {
            await StravaHttpResponseHandler.ThrowIfFaultAsync(responseMessage, _transport.Logger, cancellationToken)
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

    private string GetUrl(string path) => _transport.GetUrl(path);

    private async Task<T?> ReadFromJsonAsync<T>(HttpContent content, CancellationToken cancellationToken)
    {
        var utf8Bytes = await content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
        if (IsNullOrWhiteSpace(utf8Bytes))
        {
            return default;
        }

        return ResilientJsonDeserializer.Deserialize<T>(utf8Bytes, StravaJsonOptions.Default, _transport.Logger);
    }

    private static bool IsNullOrWhiteSpace(ReadOnlySpan<byte> utf8Bytes)
    {
        foreach (var b in utf8Bytes)
        {
            if (b is not ((byte)' ' or (byte)'\t' or (byte)'\r' or (byte)'\n'))
            {
                return false;
            }
        }

        return true;
    }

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
            return StravaClientOptions.DefaultApiBaseUrl;
        }

        if (!Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("The API base URL must be an absolute HTTP or HTTPS URL.", nameof(apiBaseUrl));
        }

        return apiBaseUrl.EndsWith('/') ? apiBaseUrl : $"{apiBaseUrl}/";
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_ownsTransport)
        {
            _transport.Dispose();
        }
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync() =>
        _ownsTransport ? _transport.DisposeAsync() : ValueTask.CompletedTask;

    private sealed class StravaHttpTransport : IAsyncDisposable, IDisposable
    {
        private readonly Func<HttpClient> _httpClientFactory;
        private readonly bool _ownsHttpClient;
        private readonly HttpClient? _ownedHttpClient;
        private readonly ITokenManager? _tokenManager;
        private readonly ITokenStore? _tokenStore;
        private readonly StravaClientOptions? _options;
        private readonly string _apiBaseUrl;
        private readonly Uri _apiBaseUri;
        private readonly RateLimiter? _shortTermRateLimiter;
        private readonly RateLimiter? _longTermRateLimiter;
        private int _disposed;

        public ILogger<StravaHttpClient> Logger { get; }
        public RateLimitState? RateLimitState { get; }
        public RateLimiter? RateLimiter { get; }

        public StravaHttpTransport(
            Func<HttpClient> httpClientFactory,
            bool ownsHttpClient,
            HttpClient? ownedHttpClient,
            ILogger<StravaHttpClient> logger,
            ITokenManager? tokenManager,
            ITokenStore? tokenStore,
            StravaClientOptions? options,
            RateLimitState? rateLimitState)
        {
            _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
            _ownsHttpClient = ownsHttpClient;
            _ownedHttpClient = ownedHttpClient;
            Logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _tokenManager = tokenManager;
            _tokenStore = tokenStore;
            _options = options;
            RateLimitState = rateLimitState;
            _apiBaseUrl = NormalizeApiBaseUrl(options?.ApiBaseUrl);
            _apiBaseUri = new Uri(_apiBaseUrl);

            if (options?.RateLimit is { Enabled: true } rateLimit)
            {
                if (rateLimit.RequestsPerFifteenMinutes <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(options),
                        rateLimit.RequestsPerFifteenMinutes,
                        "RequestsPerFifteenMinutes must be greater than zero when rate limiting is enabled.");
                }

                if (rateLimit.RequestsPerDay <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(options),
                        rateLimit.RequestsPerDay,
                        "RequestsPerDay must be greater than zero when rate limiting is enabled.");
                }

                _shortTermRateLimiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
                {
                    Window = TimeSpan.FromMinutes(15),
                    PermitLimit = rateLimit.RequestsPerFifteenMinutes,
                    QueueLimit = 0
                });

                _longTermRateLimiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
                {
                    Window = TimeSpan.FromDays(1),
                    PermitLimit = rateLimit.RequestsPerDay,
                    QueueLimit = 0
                });

                RateLimiter = RateLimiter.CreateChained(_longTermRateLimiter, _shortTermRateLimiter);
            }
        }

        public HttpClient GetHttpClient() => _httpClientFactory();

        public async Task<string?> ResolveAccessTokenAsync(
            StravaAuthContext authContext,
            HttpClient httpClient,
            CancellationToken cancellationToken)
        {
            if (!string.IsNullOrEmpty(authContext.ExplicitAccessToken))
            {
                return authContext.ExplicitAccessToken;
            }

            if (!string.IsNullOrEmpty(authContext.TokenKey))
            {
                if (_tokenManager is null)
                {
                    throw new InvalidOperationException(
                        "Token key authentication requires an ITokenManager to be configured.");
                }

                return await _tokenManager
                    .GetValidAccessTokenAsync(authContext.TokenKey, cancellationToken)
                    .ConfigureAwait(false);
            }

            if (httpClient.DefaultRequestHeaders.Authorization?.Parameter is { Length: > 0 })
            {
                // An Authorization header supplied outside this client takes precedence.
                return null;
            }

            if (_options is not null &&
                _tokenManager is not null &&
                _options.HasOAuthCredentials &&
                (!string.IsNullOrEmpty(_options.RefreshToken) || string.IsNullOrEmpty(_options.AccessToken)))
            {
                if (_tokenStore is not null)
                {
                    await TokenStoreSeeder.EnsureSeededAsync(_options, _tokenStore, cancellationToken)
                        .ConfigureAwait(false);
                }

                var key = _options.EffectiveDefaultTokenKey!;
                return await _tokenManager
                    .GetValidAccessTokenAsync(key, cancellationToken)
                    .ConfigureAwait(false);
            }

            if (!string.IsNullOrEmpty(_options?.AccessToken))
            {
                return _options.AccessToken;
            }

            return null;
        }

        public string GetUrl(string path)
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

        public string GetTelemetryPath(string url) =>
            url.StartsWith(_apiBaseUrl, StringComparison.OrdinalIgnoreCase) ? url[_apiBaseUrl.Length..] : url;

        public void Dispose() => DisposeAsync().AsTask().GetAwaiter().GetResult();

        public async ValueTask DisposeAsync()
        {
            if (Interlocked.Exchange(ref _disposed, 1) != 0)
            {
                return;
            }

            if (RateLimiter is not null)
            {
                await RateLimiter.DisposeAsync().ConfigureAwait(false);
            }

            if (_shortTermRateLimiter is not null)
            {
                await _shortTermRateLimiter.DisposeAsync().ConfigureAwait(false);
            }

            if (_longTermRateLimiter is not null)
            {
                await _longTermRateLimiter.DisposeAsync().ConfigureAwait(false);
            }

            if (_ownsHttpClient)
            {
                _ownedHttpClient?.Dispose();
            }
        }
    }
}
