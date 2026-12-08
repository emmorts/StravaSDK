using StravaSDK.OAuth.Models;

namespace StravaSDK.OAuth;

/// <summary>
/// Defines the OAuth 2.0 operations used to authorize against the Strava API.
/// </summary>
public interface IOAuthService
{
    /// <summary>
    /// Exchanges a refresh token for a new access token.
    /// </summary>
    /// <param name="refreshToken">The refresh token previously issued by Strava.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A newly issued access token, refresh token, and expiration time.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="refreshToken"/> is null or empty.</exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the configured <see cref="StravaSDK.Configuration.IStravaConfiguration"/> does not implement
    /// <see cref="StravaSDK.Configuration.IOAuth2Configuration"/>.
    /// </exception>
    /// <exception cref="Exceptions.StravaTokenException">Thrown when Strava returns an empty response.</exception>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken);

    /// <summary>
    /// Gets a URL to Strava's authorization page.
    /// </summary>
    /// <param name="scopes">The scopes to request.</param>
    /// <param name="state">An optional value echoed back in the redirect URI, typically used for CSRF protection.</param>
    /// <param name="additionalRedirectParameters">
    /// An optional object whose public properties are appended to the redirect URI query string.
    /// </param>
    /// <returns>A URL to Strava's authorization page.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the configured <see cref="StravaSDK.Configuration.IStravaConfiguration.RedirectUri"/> is null.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the configured <see cref="StravaSDK.Configuration.IStravaConfiguration"/> does not implement
    /// <see cref="StravaSDK.Configuration.IOAuth2Configuration"/>.
    /// </exception>
    /// <exception cref="Exceptions.UnrecognizedScopeException">
    /// Thrown when <paramref name="scopes"/> contains a value that is not a known Strava scope.
    /// </exception>
    /// <remarks>
    /// The authorization request uses <c>response_type=code</c> and <c>approval_prompt=auto</c>.
    /// </remarks>
    Uri GetRequestAccessUri(Scope scopes, string? state, object? additionalRedirectParameters = null);

    /// <summary>
    /// Gets a URL to Strava's authorization page with no state or additional redirect parameters.
    /// </summary>
    /// <param name="scopes">The scopes to request.</param>
    /// <returns>A URL to Strava's authorization page.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when the configured <see cref="StravaSDK.Configuration.IStravaConfiguration.RedirectUri"/> is null.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the configured <see cref="StravaSDK.Configuration.IStravaConfiguration"/> does not implement
    /// <see cref="StravaSDK.Configuration.IOAuth2Configuration"/>.
    /// </exception>
    /// <exception cref="Exceptions.UnrecognizedScopeException">
    /// Thrown when <paramref name="scopes"/> contains a value that is not a known Strava scope.
    /// </exception>
    Uri GetRequestAccessUri(Scope scopes);

    /// <summary>
    /// Exchanges the authorization code obtained from the redirect for an access token.
    /// </summary>
    /// <param name="code">The <c>code</c> parameter received in the redirect URI.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>
    /// A refresh token, access token, and access token expiration date issued upon successful authorization.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="code"/> is null or empty.</exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the configured <see cref="StravaSDK.Configuration.IStravaConfiguration"/> does not implement
    /// <see cref="StravaSDK.Configuration.IOAuth2Configuration"/>.
    /// </exception>
    /// <exception cref="Exceptions.StravaTokenException">Thrown when Strava returns an empty response.</exception>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    Task<GetTokenResponse> GetTokenAsync(string code, CancellationToken cancellationToken);

    /// <summary>
    /// Revokes an access token and its associated refresh token.
    /// </summary>
    /// <param name="accessToken">The access token to revoke.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="accessToken"/> is null or empty.</exception>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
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
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="token"/> is null or empty.</exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the configured <see cref="StravaSDK.Configuration.IStravaConfiguration"/> does not implement
    /// <see cref="StravaSDK.Configuration.IOAuth2Configuration"/>, or when the client id or client secret is empty.
    /// </exception>
    /// <exception cref="StravaSDK.Clients.Exceptions.StravaHttpException">Thrown when Strava returns an error status code.</exception>
    /// <remarks>
    /// Uses HTTP Basic authentication with the configured client id and secret.
    /// </remarks>
    Task RevokeTokenAsync(string token, bool isRefreshToken = false, CancellationToken cancellationToken = default);
}
