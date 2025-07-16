using StravaSDK.OAuth.Models;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Represents an OAuth token with expiration information.
/// </summary>
public sealed class OAuthToken
{
    /// <summary>
    /// Gets or sets the access token.
    /// </summary>
    public required string AccessToken { get; set; }

    /// <summary>
    /// Gets or sets the refresh token.
    /// </summary>
    public required string RefreshToken { get; set; }

    /// <summary>
    /// Gets or sets the token expiration time as Unix timestamp.
    /// </summary>
    public required long ExpiresAt { get; set; }

    /// <summary>
    /// Gets or sets the token type (typically "Bearer").
    /// </summary>
    public required string TokenType { get; set; }

    /// <summary>
    /// Gets a value indicating whether the token is expired.
    /// </summary>
    public bool IsExpired => DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= ExpiresAt;

    /// <summary>
    /// Gets a value indicating whether the token is near expiration (within 5 minutes).
    /// </summary>
    public bool IsNearExpiration => DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds() >= ExpiresAt;

    /// <summary>
    /// Creates an OAuthToken from a GetTokenResponse.
    /// </summary>
    /// <param name="response">The OAuth token response.</param>
    /// <returns>An OAuthToken instance.</returns>
    public static OAuthToken FromGetTokenResponse(GetTokenResponse response)
    {
        return new OAuthToken
        {
            AccessToken = response.AccessToken,
            RefreshToken = response.RefreshToken,
            ExpiresAt = response.ExpiresAt,
            TokenType = "Bearer"
        };
    }

    /// <summary>
    /// Creates an OAuthToken from a RefreshTokenResponse.
    /// </summary>
    /// <param name="response">The refresh token response.</param>
    /// <returns>An OAuthToken instance.</returns>
    public static OAuthToken FromRefreshTokenResponse(RefreshTokenResponse response)
    {
        return new OAuthToken
        {
            AccessToken = response.AccessToken,
            RefreshToken = response.RefreshToken,
            ExpiresAt = response.ExpiresAt,
            TokenType = response.TokenType
        };
    }
}