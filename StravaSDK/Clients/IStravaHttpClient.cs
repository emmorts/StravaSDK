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
    
    /// <summary>
    /// Sends a GET request and deserializes the JSON response.
    /// </summary>
    /// <typeparam name="TResult">The response payload type.</typeparam>
    /// <param name="url">The request path, relative to the configured Strava API base URL, or an absolute Strava URL.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deserialized response, or <c>null</c> for an empty body or <c>204 No Content</c>.</returns>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<TResult?> GetAsync<TResult>(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a GET request and returns the response body as a stream.
    /// Disposing the returned stream also disposes the underlying HTTP response.
    /// </summary>
    /// <param name="url">The request path, relative to the configured Strava API base URL, or an absolute Strava URL.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response body stream, or <see cref="Stream.Null"/> for <c>204 No Content</c>.</returns>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<Stream> GetStreamAsync(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a POST request without a body and returns the raw HTTP response.
    /// The caller owns the returned response and must dispose it.
    /// </summary>
    /// <param name="url">The request path, relative to the configured Strava API base URL, or an absolute Strava URL.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The HTTP response.</returns>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<HttpResponseMessage> PostAsync(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a POST request with a JSON-serialized body and returns the raw HTTP response.
    /// The caller owns the returned response and must dispose it.
    /// </summary>
    /// <typeparam name="TValue">The request body type.</typeparam>
    /// <param name="url">The request path, relative to the configured Strava API base URL, or an absolute Strava URL.</param>
    /// <param name="value">The body to serialize; when <c>null</c>, the request has no content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The HTTP response.</returns>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<HttpResponseMessage> PostAsync<TValue>(string url, TValue value, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a POST request without a body and deserializes the JSON response.
    /// </summary>
    /// <typeparam name="TResult">The response payload type.</typeparam>
    /// <param name="path">The request path, relative to the configured Strava API base URL, or an absolute Strava URL.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deserialized response, or <c>null</c> when the body is empty.</returns>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<TResult?> PostAsync<TResult>(string path, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a POST request with a JSON-serialized body and deserializes the JSON response.
    /// </summary>
    /// <typeparam name="TValue">The request body type.</typeparam>
    /// <typeparam name="TResult">The response payload type.</typeparam>
    /// <param name="url">The request path, relative to the configured Strava API base URL, or an absolute Strava URL.</param>
    /// <param name="value">The body to serialize; when <c>null</c>, the request has no content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deserialized response, or <c>null</c> when the body is empty.</returns>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<TResult?> PostAsync<TValue, TResult>(string url, TValue value, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a POST request with the supplied content and deserializes the JSON response.
    /// </summary>
    /// <typeparam name="TResult">The response payload type.</typeparam>
    /// <param name="url">The request path, relative to the configured Strava API base URL, or an absolute Strava URL.</param>
    /// <param name="content">The request content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deserialized response, or <c>null</c> when the body is empty.</returns>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<TResult?> PostAsync<TResult>(string url, HttpContent content, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a PUT request with a JSON-serialized body and deserializes the JSON response.
    /// </summary>
    /// <typeparam name="TValue">The request body type.</typeparam>
    /// <typeparam name="TResult">The response payload type.</typeparam>
    /// <param name="url">The request path, relative to the configured Strava API base URL, or an absolute Strava URL.</param>
    /// <param name="value">The body to serialize; when <c>null</c>, the request has no content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deserialized response, or <c>null</c> when the body is empty.</returns>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<TResult?> PutAsync<TValue, TResult>(string url, TValue value, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a PUT request with the supplied content and deserializes the JSON response.
    /// </summary>
    /// <typeparam name="TResult">The response payload type.</typeparam>
    /// <param name="url">The request path, relative to the configured Strava API base URL, or an absolute Strava URL.</param>
    /// <param name="content">The request content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deserialized response, or <c>null</c> when the body is empty.</returns>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<TResult?> PutAsync<TResult>(string url, HttpContent content, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a DELETE request and discards the response.
    /// </summary>
    /// <param name="url">The request path, relative to the configured Strava API base URL, or an absolute Strava URL.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task DeleteAsync(string url, CancellationToken cancellationToken = default);
}