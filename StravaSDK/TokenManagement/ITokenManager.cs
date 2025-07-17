namespace StravaSDK.TokenManagement;

/// <summary>
/// Manages OAuth tokens with automatic refresh capabilities.
/// </summary>
public interface ITokenManager
{
    /// <summary>
    /// Gets a valid access token for the specified user, automatically refreshing if necessary.
    /// </summary>
    /// <param name="clientId">The unique identifier for the user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the access token.</returns>
    /// <exception cref="TokenNotFoundException">Thrown when no token is found for the user.</exception>
    /// <exception cref="TokenRefreshException">Thrown when token refresh fails.</exception>
    Task<string> GetValidAccessTokenAsync(string clientId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stores an OAuth token for the specified user.
    /// </summary>
    /// <param name="clientId">The unique identifier for the user.</param>
    /// <param name="token">The OAuth token to store.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous store operation.</returns>
    Task StoreTokenAsync(string clientId, OAuthToken token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes an OAuth token for the specified user.
    /// </summary>
    /// <param name="clientId">The unique identifier for the user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous remove operation.</returns>
    Task RemoveTokenAsync(string clientId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Manually refreshes the token for the specified user.
    /// </summary>
    /// <param name="clientId">The unique identifier for the user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous refresh operation. The task result contains the new access token.</returns>
    /// <exception cref="TokenNotFoundException">Thrown when no token is found for the user.</exception>
    /// <exception cref="TokenRefreshException">Thrown when token refresh fails.</exception>
    Task<string> RefreshTokenAsync(string clientId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether a token exists for the specified user.
    /// </summary>
    /// <param name="clientId">The unique identifier for the user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains true if a token exists; otherwise, false.</returns>
    Task<bool> HasTokenAsync(string clientId, CancellationToken cancellationToken = default);
}