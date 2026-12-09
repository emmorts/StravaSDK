namespace StravaSDK.TokenManagement;

/// <summary>
/// Provides abstraction for storing and retrieving OAuth tokens.
/// </summary>
/// <remarks>
/// Tokens are addressed by a caller-supplied key (for example, an athlete ID, user ID,
/// or the OAuth client ID by default).
/// </remarks>
public interface ITokenStore
{
    /// <summary>
    /// Stores an OAuth token for the specified key, replacing any existing token.
    /// </summary>
    /// <param name="key">The unique identifier for the token, by convention the OAuth client id.</param>
    /// <param name="token">The OAuth token to store.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous store operation.</returns>
    Task StoreTokenAsync(string key, OAuthToken token, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves an OAuth token for the specified key.
    /// </summary>
    /// <param name="key">The unique identifier for the token, by convention the OAuth client id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous retrieve operation. The task result contains the OAuth token if found; otherwise, null.</returns>
    Task<OAuthToken?> GetTokenAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes an OAuth token for the specified key.
    /// </summary>
    /// <param name="key">The unique identifier for the token, by convention the OAuth client id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous remove operation.</returns>
    Task RemoveTokenAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether a token exists for the specified key.
    /// </summary>
    /// <param name="key">The unique identifier for the token, by convention the OAuth client id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains true if a token exists; otherwise, false.</returns>
    Task<bool> HasTokenAsync(string key, CancellationToken cancellationToken = default);
}
