namespace StravaSDK.TokenManagement;

/// <summary>
/// Manages OAuth tokens with automatic refresh capabilities.
/// </summary>
/// <remarks>
/// Tokens are addressed by a caller-supplied key (for example, an athlete ID, user ID,
/// or the OAuth client ID by default). Use <see cref="IStravaClient.WithTokenKey"/> to bind
/// API calls to a specific key.
/// </remarks>
public interface ITokenManager
{
    /// <summary>
    /// Gets a valid access token for the specified key, automatically refreshing it when it has expired
    /// or is within five minutes of expiring.
    /// </summary>
    /// <param name="key">The unique identifier for the token, by convention the OAuth client id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the access token.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="key"/> is null or empty.</exception>
    /// <exception cref="TokenNotFoundException">Thrown when no token is found for the provided key.</exception>
    /// <exception cref="TokenRefreshException">Thrown when token refresh fails.</exception>
    Task<string> GetValidAccessTokenAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stores an OAuth token for the specified key, replacing any existing token.
    /// </summary>
    /// <param name="key">The unique identifier for the token, by convention the OAuth client id.</param>
    /// <param name="token">The OAuth token to store.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous store operation.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="key"/> is null or empty.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="token"/> is null.</exception>
    Task StoreTokenAsync(string key, OAuthToken token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes an OAuth token for the specified key.
    /// </summary>
    /// <param name="key">The unique identifier for the token, by convention the OAuth client id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous remove operation.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="key"/> is null or empty.</exception>
    Task RemoveTokenAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Manually refreshes the token for the specified key, regardless of its expiration.
    /// </summary>
    /// <param name="key">The unique identifier for the token, by convention the OAuth client id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous refresh operation. The task result contains the new access token.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="key"/> is null or empty.</exception>
    /// <exception cref="TokenNotFoundException">Thrown when no token is found for the provided key.</exception>
    /// <exception cref="TokenRefreshException">Thrown when token refresh fails.</exception>
    Task<string> RefreshTokenAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether a token exists for the specified key.
    /// </summary>
    /// <param name="key">The unique identifier for the token, by convention the OAuth client id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains true if a token exists; otherwise, false.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="key"/> is null or empty.</exception>
    Task<bool> HasTokenAsync(string key, CancellationToken cancellationToken = default);
}
