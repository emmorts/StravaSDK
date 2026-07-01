using System.Diagnostics;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using StravaSDK.Serialization;
using StravaSDK.Telemetry;

namespace StravaSDK.Clients;

/// <summary>
/// Implementation of IAuthenticationApiClient. Intended for internal SDK use.
/// </summary>
public class AuthenticationApiClient : IAuthenticationApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<AuthenticationApiClient> _logger;

    public AuthenticationApiClient(HttpClient httpClient, ILogger<AuthenticationApiClient> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _httpClient.BaseAddress = new Uri("https://www.strava.com/api/v3/");
    }

    public async Task<TResult?> GetAsync<TResult>(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Get, url, null, cancellationToken).ConfigureAwait(false);
        return await response.Content.ReadFromJsonAsync<TResult>(StravaJsonOptions.Default, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<TResult?> PostAsync<TResult>(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Post, url, null, cancellationToken).ConfigureAwait(false);
        return await response.Content.ReadFromJsonAsync<TResult>(StravaJsonOptions.Default, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task PostAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Post, url, null, cancellationToken).ConfigureAwait(false);
    }

    public async Task DeleteAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await SendAsync(HttpMethod.Delete, url, null, cancellationToken).ConfigureAwait(false);
    }

    private async Task<HttpResponseMessage> SendAsync(
        HttpMethod method,
        string url,
        HttpContent? content,
        CancellationToken cancellationToken)
    {
        using var activity = StravaTelemetry.ActivitySource.StartActivity("strava.auth.http", ActivityKind.Client);
        activity?.SetTag("http.request.method", method.Method);
        activity?.SetTag("url.path", url);

        _logger.LogDebug("{Method} {Url}", method, HttpUrlHelper.SanitizeForLogging(url));

        using var request = new HttpRequestMessage(method, url) { Content = content };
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
