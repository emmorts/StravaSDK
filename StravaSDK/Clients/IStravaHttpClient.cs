using StravaSDK.Configuration;

namespace StravaSDK.Clients;

public interface IStravaHttpClient
{
    void Configure(IStravaConfiguration configuration);
    
    Task<TResult> GetAsync<TResult>(string url, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> PostAsync(string url, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> PostAsync<TValue>(string url, TValue value, CancellationToken cancellationToken = default);
    Task<TResult?> PostAsync<TResult>(string path, CancellationToken cancellationToken = default);
    Task<TResult?> PostAsync<TValue, TResult>(string url, TValue value, CancellationToken cancellationToken = default);
}