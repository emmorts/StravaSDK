using StravaSDK.OAuth.Models;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Represents an immutable OAuth token with expiration information.
/// </summary>
public sealed class OAuthToken
{
    /// <summary>
    /// Gets the access token.
    /// </summary>
    public required string AccessToken { get; init; }

    /// <summary>
    /// Gets the refresh token.
    /// </summary>
    public required string RefreshToken { get; init; }

    /// <summary>
    /// Gets the UTC time at which the access token expires.
    /// </summary>
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>
    /// Gets the token type, typically <c>Bearer</c>.
    /// </summary>
    public required string TokenType { get; init; }

    /// <summary>
    /// Gets a value indicating whether the access token has expired, based on the current UTC time.
    /// </summary>
    public bool IsExpired => DateTimeOffset.UtcNow >= ExpiresAt;

    /// <summary>
    /// Gets a value indicating whether the access token expires within the next five minutes,
    /// the threshold at which <see cref="TokenManager"/> refreshes it proactively.
    /// </summary>
    public bool IsNearExpiration => DateTimeOffset.UtcNow.AddMinutes(5) >= ExpiresAt;

    /// <summary>
    /// Creates an <see cref="OAuthToken"/> from an authorization-code token response.
    /// </summary>
    /// <param name="response">The token response returned by the authorization-code exchange.</param>
    /// <returns>An <see cref="OAuthToken"/> containing the access token, refresh token, and expiration.</returns>
    /// <remarks>The token type is set to <c>Bearer</c>, which is what Strava issues.</remarks>
    public static OAuthToken FromGetTokenResponse(GetTokenResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        return new OAuthToken
        {
            AccessToken = response.AccessToken,
            RefreshToken = response.RefreshToken,
            ExpiresAt = DateTimeOffset.FromUnixTimeSeconds(response.ExpiresAt),
            TokenType = "Bearer"
        };
    }

    /// <summary>
    /// Creates an <see cref="OAuthToken"/> from a token refresh response.
    /// </summary>
    /// <param name="response">The response returned by the token refresh endpoint.</param>
    /// <returns>An <see cref="OAuthToken"/> containing the newly issued access token, refresh token, and expiration.</returns>
    /// <remarks>
    /// The refresh token from the response is retained, since Strava may rotate it on each refresh.
    /// </remarks>
    public static OAuthToken FromRefreshTokenResponse(RefreshTokenResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);

        return new OAuthToken
        {
            AccessToken = response.AccessToken,
            RefreshToken = response.RefreshToken,
            ExpiresAt = DateTimeOffset.FromUnixTimeSeconds(response.ExpiresAt),
            TokenType = response.TokenType
        };
    }

    /// <summary>
    /// Creates an <see cref="OAuthToken"/> from individually supplied configuration values.
    /// </summary>
    /// <param name="accessToken">The access token.</param>
    /// <param name="refreshToken">The refresh token.</param>
    /// <param name="expiresAt">
    /// The access token expiration timestamp. A value that is not in the future marks the token as expired.
    /// </param>
    /// <returns>An <see cref="OAuthToken"/> containing the supplied values and a token type of <c>Bearer</c>.</returns>
    public static OAuthToken FromConfiguration(string accessToken, string refreshToken, DateTimeOffset expiresAt) =>
        new()
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt,
            TokenType = "Bearer"
        };
}
