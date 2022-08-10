using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Common;
using StravaSDK.Configuration;

namespace StravaSDK.Clients;

public sealed class StravaHttpClient : IStravaHttpClient
{
    private const string ApiBaseUrl = "https://www.strava.com/api/v3/";

    private IStravaConfiguration? _configuration;
    
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonSerializerOptions;
    private readonly ILogger<StravaHttpClient> _logger;

    public StravaHttpClient(HttpClient httpClient, ILogger<StravaHttpClient> logger)
    {
        _jsonSerializerOptions = GetJsonSerializerOptions();
        _httpClient = httpClient;
        _logger = logger;
    }

    public void Configure(IStravaConfiguration configuration)
    {
        _configuration = configuration;

        if (!string.IsNullOrEmpty(configuration.AccessToken))
        {
            SetAuthorization(configuration.AccessToken);
        }
    }

    public async Task<TResult> GetAsync<TResult>(string path, CancellationToken cancellationToken = default)
    {
        var url = $"{ApiBaseUrl}{path}";
        
        _logger.LogInformation("GET {url}", url);
        
        var responseMessage = _httpClient.GetAsync(url, cancellationToken);

        using var response = await responseMessage.ConfigureAwait(false);
        
        if (!response.IsSuccessStatusCode)
        {
            var fault = await ReadFromJsonAsyncHelper<Fault>(response.Content, cancellationToken);

            throw new StravaClientException(fault);
        }
        
        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return default;
        }
            
        return await ReadFromJsonAsyncHelper<TResult>(response.Content, cancellationToken).ConfigureAwait(false);
    }
    
    public async Task<HttpResponseMessage> PostAsync(string path, CancellationToken cancellationToken = default)
    {
        var url = $"{ApiBaseUrl}{path}";
        
        _logger.LogInformation("POST {url}", url);
        
        return await _httpClient.PostAsync(url, null, cancellationToken);
    }
    
    public async Task<HttpResponseMessage> PostAsync<TValue>(string path, TValue value, CancellationToken cancellationToken = default)
    {
        var url = $"{ApiBaseUrl}{path}";
        
        _logger.LogInformation("POST {url}", url);
        
        return await _httpClient.PostAsJsonAsync(url, value, _jsonSerializerOptions, cancellationToken);
    }
    
    public async Task<TResult?> PostAsync<TResult>(string path, CancellationToken cancellationToken = default)
    {
        var url = $"{ApiBaseUrl}{path}";
        
        _logger.LogInformation("POST {url}", url);
        
        var responseMessage = _httpClient.PostAsync(url, null, cancellationToken);

        using var response = await responseMessage.ConfigureAwait(false);
            
        return await ReadFromJsonAsyncHelper<TResult>(response.Content!, cancellationToken).ConfigureAwait(false);
    }
    
    public async Task<TResult?> PostAsync<TValue, TResult>(string path, TValue value, CancellationToken cancellationToken = default)
    {
        var url = $"{ApiBaseUrl}{path}";
        
        _logger.LogInformation("POST {url}", url);
        
        var content = JsonContent.Create(value, mediaType: null, _jsonSerializerOptions);
        var responseMessage = _httpClient.PostAsync(url, content, cancellationToken);

        using var response = await responseMessage.ConfigureAwait(false);
            
        return await ReadFromJsonAsyncHelper<TResult>(response.Content!, cancellationToken).ConfigureAwait(false);
    }
    
    private Task<T?> ReadFromJsonAsyncHelper<T>(HttpContent content, CancellationToken cancellationToken)
    {
        return content.ReadFromJsonAsync<T>(_jsonSerializerOptions, cancellationToken);
    }
    
    private static JsonSerializerOptions GetJsonSerializerOptions()
    {
        return new JsonSerializerOptions(JsonSerializerDefaults.Web);
    }
    
    private void SetAuthorization(string accessToken)
    {
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");
    }
}