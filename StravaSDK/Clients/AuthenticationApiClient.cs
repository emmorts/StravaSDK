using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Microsoft.Extensions.Logging;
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
    private readonly HttpClient _httpClient;
    private readonly ILogger<AuthenticationApiClient> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticationApiClient"/> class and points the
    /// supplied <see cref="HttpClient"/> at <c>https://www.strava.com/api/v3/</c>.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to send requests.</param>
    /// <param name="logger">The logger.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="httpClient"/> or <paramref name="logger"/> is <c>null</c>.</exception>
    public AuthenticationApiClient(HttpClient httpClient, ILogger<AuthenticationApiClient> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _httpClient.BaseAddress = new Uri("https://www.strava.com/api/v3/");
    }

    /// <inheritdoc />
    public async Task<TResult?> GetAsync<TResult>(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Get, url, null, null, cancellationToken).ConfigureAwait(false);
        return await response.Content.ReadFromJsonAsync<TResult>(StravaJsonOptions.Default, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<TResult?> PostAsync<TResult>(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Post, url, null, null, cancellationToken).ConfigureAwait(false);
        return await response.Content.ReadFromJsonAsync<TResult>(StravaJsonOptions.Default, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task PostAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Post, url, null, null, cancellationToken).ConfigureAwait(false);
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
        using var response = await SendAsync(HttpMethod.Post, url, content, authorization, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Delete, url, null, null, cancellationToken).ConfigureAwait(false);
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string url,
        HttpContent? content,
        AuthenticationHeaderValue? authorization,
        CancellationToken cancellationToken)
    {
        using var activity = StravaTelemetry.ActivitySource.StartActivity("strava.auth.http", ActivityKind.Client);
        activity?.SetTag("http.request.method", method.Method);
        activity?.SetTag("url.path", url);

        _logger.LogDebug("{Method} {Url}", method, HttpUrlHelper.SanitizeForLogging(url));

        using var request = new HttpRequestMessage(method, url) { Content = content };
        if (authorization is not null)
        {
            request.Headers.Authorization = authorization;
        }

        var response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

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
