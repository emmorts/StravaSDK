namespace StravaSDK.TokenManagement;

/// <summary>
/// Manages OAuth tokens with automatic refresh capabilities.
/// </summary>
public interface ITokenManager
{
    /// <summary>
    /// Gets a valid access token for the specified key, automatically refreshing if necessary.
    /// </summary>
    /// <param name="key">The unique identifier for the access token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the access token.</returns>
    /// <exception cref="TokenNotFoundException">Thrown when no token is found for the provided key.</exception>
    /// <exception cref="TokenRefreshException">Thrown when token refresh fails.</exception>
    Task<string> GetValidAccessTokenAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stores an OAuth token for the specified key.
    /// </summary>
    /// <param name="key">The unique identifier for the access token.</param>
    /// <param name="token">The OAuth token to store.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous store operation.</returns>
    Task StoreTokenAsync(string key, OAuthToken token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes an OAuth token for the specified key.
    /// </summary>
    /// <param name="key">The unique identifier for the access token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous remove operation.</returns>
    Task RemoveTokenAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Manually refreshes the token for the specified key.
    /// </summary>
    /// <param name="key">The unique identifier for the access token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous refresh operation. The task result contains the new access token.</returns>
    /// <exception cref="TokenNotFoundException">Thrown when no token is found for the provided key.</exception>
    /// <exception cref="TokenRefreshException">Thrown when token refresh fails.</exception>
    Task<string> RefreshTokenAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether a token exists for the specified key.
    /// </summary>
    /// <param name="key">The unique identifier for the access token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains true if a token exists; otherwise, false.</returns>
    Task<bool> HasTokenAsync(string key, CancellationToken cancellationToken = default);
}