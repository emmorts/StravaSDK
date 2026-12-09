using StravaSDK.OAuth.Models;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Helper methods for storing tokens obtained from OAuth responses.
/// </summary>
public static class TokenStorageHelper
{
    /// <summary>
    /// Stores a token obtained from the OAuth authorization-code exchange.
    /// </summary>
    /// <param name="tokenManager">The token manager instance.</param>
    /// <param name="key">The token store key (for example, an athlete ID, user ID, or OAuth client ID).</param>
    /// <param name="tokenResponse">The token response from the OAuth flow.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task StoreOAuthTokenAsync(
        this ITokenManager tokenManager,
        string key,
        GetTokenResponse tokenResponse,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tokenManager);
        var oauthToken = OAuthToken.FromGetTokenResponse(tokenResponse);
        await tokenManager.StoreTokenAsync(key, oauthToken, cancellationToken);
    }

    /// <summary>
    /// Stores a token obtained from the OAuth refresh flow.
    /// </summary>
    /// <param name="tokenManager">The token manager instance.</param>
    /// <param name="key">The token store key (for example, an athlete ID, user ID, or OAuth client ID).</param>
    /// <param name="refreshResponse">The refresh token response.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task StoreRefreshTokenAsync(
        this ITokenManager tokenManager,
        string key,
        RefreshTokenResponse refreshResponse,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(tokenManager);
        var oauthToken = OAuthToken.FromRefreshTokenResponse(refreshResponse);
        await tokenManager.StoreTokenAsync(key, oauthToken, cancellationToken);
    }
}
