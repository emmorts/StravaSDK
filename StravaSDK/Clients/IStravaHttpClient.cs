namespace StravaSDK.Clients;

public interface IStravaHttpClient
{
    void SetAccessToken(string accessToken);
    void SetAccessTokenForNextRequest(string accessToken);
    void AddRateLimiter(int requestsPerFifteenMinutes, int requestsPerDay);
    
    Task<TResult?> GetAsync<TResult>(string url, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> PostAsync(string url, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> PostAsync<TValue>(string url, TValue value, CancellationToken cancellationToken = default);
    Task<TResult?> PostAsync<TResult>(string path, CancellationToken cancellationToken = default);
    Task<TResult?> PostAsync<TValue, TResult>(string url, TValue value, CancellationToken cancellationToken = default);
    Task<TResult?> PostAsync<TResult>(string url, HttpContent content, CancellationToken cancellationToken = default);
    Task<TResult?> PutAsync<TValue, TResult>(string url, TValue value, CancellationToken cancellationToken = default);
    Task DeleteAsync(string url, CancellationToken cancellationToken = default);
}