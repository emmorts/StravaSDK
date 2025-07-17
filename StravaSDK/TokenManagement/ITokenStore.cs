namespace StravaSDK.TokenManagement;

/// <summary>
/// Provides abstraction for storing and retrieving OAuth tokens.
/// </summary>
public interface ITokenStore
{
    /// <summary>
    /// Stores an OAuth token for the specified user.
    /// </summary>
    /// <param name="clientId">The unique identifier for the user.</param>
    /// <param name="token">The OAuth token to store.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous store operation.</returns>
    Task StoreTokenAsync(string clientId, OAuthToken token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves an OAuth token for the specified user.
    /// </summary>
    /// <param name="clientId">The unique identifier for the user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous retrieve operation. The task result contains the OAuth token if found; otherwise, null.</returns>
    Task<OAuthToken?> GetTokenAsync(string clientId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes an OAuth token for the specified user.
    /// </summary>
    /// <param name="clientId">The unique identifier for the user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous remove operation.</returns>
    Task RemoveTokenAsync(string clientId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether a token exists for the specified user.
    /// </summary>
    /// <param name="clientId">The unique identifier for the user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains true if a token exists; otherwise, false.</returns>
    Task<bool> HasTokenAsync(string clientId, CancellationToken cancellationToken = default);
}