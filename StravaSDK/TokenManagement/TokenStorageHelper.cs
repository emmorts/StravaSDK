using StravaSDK.OAuth.Models;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Helper class for common token storage operations.
/// </summary>
public static class TokenStorageHelper
{
    /// <summary>
    /// Stores a token obtained from the OAuth flow.
    /// </summary>
    /// <param name="tokenManager">The token manager instance.</param>
    /// <param name="clientId">The OAuth client id, which is also used as the token store key.</param>
    /// <param name="tokenResponse">The token response from OAuth flow.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task StoreOAuthTokenAsync(
        this ITokenManager tokenManager,
        string clientId,
        GetTokenResponse tokenResponse,
        CancellationToken cancellationToken = default)
    {
        var oauthToken = OAuthToken.FromGetTokenResponse(tokenResponse);
        await tokenManager.StoreTokenAsync(clientId, oauthToken, cancellationToken);
    }

    /// <summary>
    /// Stores a token obtained from the refresh flow.
    /// </summary>
    /// <param name="tokenManager">The token manager instance.</param>
    /// <param name="clientId">The OAuth client id, which is also used as the token store key.</param>
    /// <param name="refreshResponse">The refresh token response.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public static async Task StoreRefreshTokenAsync(
        this ITokenManager tokenManager,
        string clientId,
        RefreshTokenResponse refreshResponse,
        CancellationToken cancellationToken = default)
    {
        var oauthToken = OAuthToken.FromRefreshTokenResponse(refreshResponse);
        await tokenManager.StoreTokenAsync(clientId, oauthToken, cancellationToken);
    }
}