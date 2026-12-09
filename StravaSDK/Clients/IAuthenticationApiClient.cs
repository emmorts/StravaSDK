namespace StravaSDK.Clients;

/// <summary>
/// Defines a simple HTTP client specifically for authentication requests to prevent circular dependencies.
/// </summary>
public interface IAuthenticationApiClient
{
    /// <summary>
    /// Sends a GET request and deserializes the JSON response.
    /// </summary>
    /// <typeparam name="TResult">The response payload type.</typeparam>
    /// <param name="url">The request path, relative to the Strava API base address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deserialized response, or <c>null</c> when the response body is empty.</returns>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<TResult?> GetAsync<TResult>(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a POST request and deserializes the JSON response.
    /// </summary>
    /// <typeparam name="TResult">The response payload type.</typeparam>
    /// <param name="url">The request path, relative to the Strava API base address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deserialized response, or <c>null</c> when the response body is empty.</returns>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<TResult?> PostAsync<TResult>(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a POST request with the supplied content and deserializes the JSON response.
    /// </summary>
    /// <typeparam name="TResult">The response payload type.</typeparam>
    /// <param name="url">The request path, relative to the Strava API base address.</param>
    /// <param name="content">The HTTP request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deserialized response, or <c>null</c> when the response body is empty.</returns>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<TResult?> PostAsync<TResult>(string url, HttpContent content, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a POST request with an empty body and discards the response.
    /// </summary>
    /// <param name="url">The request path, relative to the Strava API base address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task PostAsync(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a POST request authenticated with HTTP Basic credentials taken from the specified user name and password.
    /// </summary>
    /// <param name="url">The request path, relative to the Strava API base address.</param>
    /// <param name="content">The request body.</param>
    /// <param name="userName">The user name for HTTP Basic authentication.</param>
    /// <param name="password">The password for HTTP Basic authentication.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task PostAsync(string url, HttpContent content, string userName, string password, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a DELETE request and discards the response.
    /// </summary>
    /// <param name="url">The request path, relative to the Strava API base address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task DeleteAsync(string url, CancellationToken cancellationToken = default);
}
