namespace StravaSDK.Clients;

/// <summary>
/// HTTP client for Strava API with automatic token management, rate limiting, and error handling.
/// </summary>
public interface IStravaHttpClient : IAsyncDisposable, IDisposable
{
    /// <summary>
    /// Sets the access token for all subsequent requests.
    /// </summary>
    /// <param name="accessToken">The access token to set.</param>
    void SetAccessToken(string accessToken);
    
    /// <summary>
    /// Sets the access token for the next request only.
    /// </summary>
    /// <param name="accessToken">The access token to set.</param>
    void SetAccessTokenForNextRequest(string accessToken);
    
    /// <summary>
    /// Configures rate limiting for the client.
    /// </summary>
    /// <param name="requestsPerFifteenMinutes">The number of requests allowed per 15 minutes.</param>
    /// <param name="requestsPerDay">The number of requests allowed per day.</param>
    void AddRateLimiter(int requestsPerFifteenMinutes, int requestsPerDay);
    
    /// <summary>
    /// Manually refreshes the access token using the configured refresh token.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new access token.</returns>
    /// <exception cref="InvalidOperationException">Thrown when token refresh is not supported by the current configuration.</exception>
    Task<string> RefreshTokenAsync(CancellationToken cancellationToken = default);
    
    Task<TResult?> GetAsync<TResult>(string url, CancellationToken cancellationToken = default);
    Task<Stream> GetStreamAsync(string url, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> PostAsync(string url, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> PostAsync<TValue>(string url, TValue value, CancellationToken cancellationToken = default);
    Task<TResult?> PostAsync<TResult>(string path, CancellationToken cancellationToken = default);
    Task<TResult?> PostAsync<TValue, TResult>(string url, TValue value, CancellationToken cancellationToken = default);
    Task<TResult?> PostAsync<TResult>(string url, HttpContent content, CancellationToken cancellationToken = default);
    Task<TResult?> PutAsync<TValue, TResult>(string url, TValue value, CancellationToken cancellationToken = default);
    Task<TResult?> PutAsync<TResult>(string url, HttpContent content, CancellationToken cancellationToken = default);
    Task DeleteAsync(string url, CancellationToken cancellationToken = default);
}