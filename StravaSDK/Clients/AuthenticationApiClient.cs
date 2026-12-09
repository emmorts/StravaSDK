using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using StravaSDK.Serialization;
using StravaSDK.Telemetry;

namespace StravaSDK.Clients;

/// <summary>
/// Implementation of <see cref="IAuthenticationApiClient"/> that sends requests to the Strava API
/// without the token manager or rate limiter used by <see cref="StravaHttpClient"/>.
/// Intended for internal SDK use.
/// </summary>
public class AuthenticationApiClient : IAuthenticationApiClient
{
    private readonly Func<HttpClient> _httpClientFactory;
    private readonly ILogger<AuthenticationApiClient> _logger;
    private readonly string _apiBaseUrl;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticationApiClient"/> class using the supplied
    /// <see cref="HttpClient"/>.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to send requests.</param>
    /// <param name="logger">Optional logger; defaults to <see cref="NullLogger{AuthenticationApiClient}.Instance"/>.</param>
    /// <param name="options">Optional client options supplying <see cref="StravaClientOptions.ApiBaseUrl"/>.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="httpClient"/> is <see langword="null"/>.</exception>
    public AuthenticationApiClient(
        HttpClient httpClient,
        ILogger<AuthenticationApiClient>? logger = null,
        StravaClientOptions? options = null)
        : this(
            () => httpClient ?? throw new ArgumentNullException(nameof(httpClient)),
            logger ?? NullLogger<AuthenticationApiClient>.Instance,
            options)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
    }

    internal AuthenticationApiClient(
        Func<HttpClient> httpClientFactory,
        ILogger<AuthenticationApiClient> logger,
        StravaClientOptions? options = null)
    {
        _httpClientFactory = httpClientFactory ?? throw new ArgumentNullException(nameof(httpClientFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _apiBaseUrl = StravaHttpClient.NormalizeApiBaseUrl(options?.ApiBaseUrl);
    }

    /// <inheritdoc />
    public async Task<TResult?> GetAsync<TResult>(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Get, ResolveUrl(url), null, null, cancellationToken).ConfigureAwait(false);
        return await response.Content.ReadFromJsonAsync<TResult>(StravaJsonOptions.Default, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TResult?> PostAsync<TResult>(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Post, ResolveUrl(url), null, null, cancellationToken).ConfigureAwait(false);
        return await response.Content.ReadFromJsonAsync<TResult>(StravaJsonOptions.Default, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TResult?> PostAsync<TResult>(string url, HttpContent content, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Post, ResolveUrl(url), content, null, cancellationToken).ConfigureAwait(false);
        return await response.Content.ReadFromJsonAsync<TResult>(StravaJsonOptions.Default, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task PostAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Post, ResolveUrl(url), null, null, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task PostAsync(
        string url,
        HttpContent content,
        string userName,
        string password,
        CancellationToken cancellationToken = default)
    {
        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{userName}:{password}"));
        var authorization = new AuthenticationHeaderValue("Basic", credentials);
        using var response = await SendAsync(HttpMethod.Post, ResolveUrl(url), content, authorization, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Delete, ResolveUrl(url), null, null, cancellationToken).ConfigureAwait(false);
    }

    private string ResolveUrl(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out _) ? url : $"{_apiBaseUrl}{url}";

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string url,
        HttpContent? content,
        AuthenticationHeaderValue? authorization,
        CancellationToken cancellationToken)
    {
        var sanitizedUrl = HttpUrlHelper.SanitizeForLogging(url);
        using var activity = StravaTelemetry.ActivitySource.StartActivity("strava.auth.http", ActivityKind.Client);
        activity?.SetTag("http.request.method", method.Method);
        activity?.SetTag("url.path", sanitizedUrl);

        if (_logger.IsEnabled(LogLevel.Debug))
        {
            StravaLog.HttpRequest(_logger, method, sanitizedUrl);
        }

        using var request = new HttpRequestMessage(method, url) { Content = content };
        if (authorization is not null)
        {
            request.Headers.Authorization = authorization;
        }

        var httpClient = _httpClientFactory();
        var response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

        StravaTelemetry.HttpRequests.Add(1);
        activity?.SetTag("http.response.status_code", (int)response.StatusCode);

        try
        {
            await StravaHttpResponseHandler.ThrowIfFaultAsync(response, _logger, cancellationToken)
                .ConfigureAwait(false);
            activity?.SetStatus(ActivityStatusCode.Ok);
            return response;
        }
        catch
        {
            activity?.SetStatus(ActivityStatusCode.Error);
            response.Dispose();
            throw;
        }
    }
}
