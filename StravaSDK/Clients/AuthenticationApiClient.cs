using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StravaSDK.Clients;

/// <summary>
/// Implementation of IAuthenticationApiClient. Intended for internal SDK use.
/// </summary>
public class AuthenticationApiClient : IAuthenticationApiClient
{
    private readonly HttpClient _httpClient;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    public AuthenticationApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://www.strava.com/api/v3/");
    }

    public async Task<TResult?> GetAsync<TResult>(string url, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TResult>(JsonOptions, cancellationToken);
    }

    public async Task<TResult?> PostAsync<TResult>(string url, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsync(url, null, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<TResult>(JsonOptions, cancellationToken);
    }
    
    public async Task PostAsync(string url, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsync(url, null, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
    
    public async Task DeleteAsync(string url, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.DeleteAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
