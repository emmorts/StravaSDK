using StravaSDK.OAuth.Models;

namespace StravaSDK.OAuth;

/// <summary>
/// Defines the OAuth 2.0 operations used to authorize against the Strava API.
/// </summary>
public interface IOAuthService
{
    /// <summary>
    /// Builds a URL to Strava's OAuth 2.0 authorization page.
    /// </summary>
    /// <param name="scopes">The scopes to request.</param>
    /// <param name="state">An optional value echoed back in the redirect URI, typically used for CSRF protection.</param>
    /// <param name="additionalRedirectParameters">
    /// An optional object whose public properties are appended to the redirect URI query string.
    /// </param>
    /// <returns>A URL to Strava's authorization page.</returns>
    /// <exception cref="InvalidOperationException">
    /// Thrown when <see cref="StravaClientOptions.ClientId"/> or <see cref="StravaClientOptions.RedirectUri"/> is not configured.
    /// </exception>
    /// <exception cref="Exceptions.UnrecognizedScopeException">
    /// Thrown when <paramref name="scopes"/> contains a value that is not a known Strava scope.
    /// </exception>
    /// <remarks>
    /// The authorization request uses <c>response_type=code</c> and <c>approval_prompt=auto</c>.
    /// </remarks>
    Uri GetAuthorizationUri(Scope scopes, string? state = null, object? additionalRedirectParameters = null);

    /// <summary>
    /// Exchanges the authorization code obtained from the OAuth callback for an access and refresh token pair.
    /// </summary>
    /// <param name="code">The <c>code</c> parameter received in the redirect URI.</param>
    /// <param name="tokenKey">
    /// Optional token store key under which to store the resulting token when <paramref name="storeToken"/> is <see langword="true"/>.
    /// Defaults to the active client's token key or <see cref="StravaClientOptions.EffectiveDefaultTokenKey"/>.
    /// </param>
    /// <param name="storeToken">
    /// Whether to persist the returned token via <see cref="TokenManagement.ITokenManager"/> when available and a key is known.
    /// Defaults to <see langword="true"/>.
    /// </param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// A refresh token, access token, and access token expiration issued upon successful authorization.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="code"/> is <see langword="null"/> or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when OAuth client credentials are not configured.</exception>
    /// <exception cref="Exceptions.StravaTokenException">Thrown when Strava returns an empty response.</exception>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<GetTokenResponse> ExchangeCodeAsync(
        string code,
        string? tokenKey = null,
        bool storeToken = true,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Exchanges a refresh token for a new access token.
    /// </summary>
    /// <param name="refreshToken">The refresh token previously issued by Strava.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A newly issued access token, refresh token, and expiration time.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="refreshToken"/> is <see langword="null"/> or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when OAuth client credentials are not configured.</exception>
    /// <exception cref="Exceptions.StravaTokenException">Thrown when Strava returns an empty response.</exception>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default);

    /// <summary>
    /// Revokes an access token or refresh token using Strava's recommended revoke endpoint.
    /// </summary>
    /// <param name="token">The access token or refresh token to revoke.</param>
    /// <param name="isRefreshToken"><see langword="true"/> when <paramref name="token"/> is a refresh token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="token"/> is <see langword="null"/> or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when OAuth client credentials are not configured.</exception>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    /// <remarks>
    /// Uses HTTP Basic authentication with the configured client ID and secret.
    /// </remarks>
    Task RevokeTokenAsync(string token, bool isRefreshToken = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Revokes an access token and its associated refresh token via Strava's legacy deauthorize endpoint.
    /// </summary>
    /// <param name="accessToken">The access token to revoke.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="accessToken"/> is <see langword="null"/> or empty.</exception>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    /// <remarks>
    /// Prefer <see cref="RevokeTokenAsync"/>; this endpoint is supported only until June 1, 2027.
    /// </remarks>
    Task DeauthorizeAsync(string accessToken, CancellationToken cancellationToken = default);
}
