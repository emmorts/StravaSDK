using StravaSDK.OAuth.Models;

namespace StravaSDK.OAuth;

public interface IOAuthService
{
    /// <summary>
    /// Attempts to get an access token from the given refresh token.
    /// </summary>
    /// <param name="refreshToken"></param>
    /// <param name="cancellationToken"></param>
    /// <returns>A newly issued access token.</returns>
    Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken);

    /// <summary>
    /// Get an URL to Strava's authorization page
    /// </summary>
    /// <param name="scopes">Requested scopes</param>
    /// <param name="state">Returned in redirect URI</param>
    /// <param name="additionalRedirectParameters">Additional parameters to be added to the query string of redirect URI</param>
    /// <returns>URL to Strava's authorization page</returns>
    Uri GetRequestAccessUri(Scope scopes, string? state, object? additionalRedirectParameters = null);
    
    /// <summary>
    /// Get an URL to Strava's authorization page
    /// </summary>
    /// <param name="scopes">Requested scopes</param>
    /// <returns>URL to Strava's authorization page</returns>
    Uri GetRequestAccessUri(Scope scopes);
    
    /// <summary>
    /// Retrieve an access token from the given code.
    /// </summary>
    /// <param name="code">The code parameter obtained in the redirect. </param>
    /// <param name="cancellationToken"></param>
    /// <returns>A refresh token, access token, and access token expiration date will be issued upon successful authentication.</returns>
    Task<GetTokenResponse> GetTokenAsync(string code, CancellationToken cancellationToken);

    /// <summary>
    /// Revoke an access token and its associated refresh token.
    /// </summary>
    /// <param name="accessToken">Access token to revoke.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <remarks>
    /// Prefer <see cref="RevokeTokenAsync"/>; this endpoint is supported only until June 1, 2027.
    /// </remarks>
    Task DeauthorizeAsync(string accessToken, CancellationToken cancellationToken);

    /// <summary>
    /// Revokes an access token or refresh token using Strava's recommended revoke endpoint.
    /// </summary>
    /// <param name="token">The access token or refresh token to revoke.</param>
    /// <param name="isRefreshToken">True when <paramref name="token"/> is a refresh token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <remarks>
    /// Uses HTTP Basic authentication with the configured client id and secret.
    /// </remarks>
    Task RevokeTokenAsync(string token, bool isRefreshToken = false, CancellationToken cancellationToken = default);
}