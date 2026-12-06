using StravaSDK.Authentication;

namespace StravaSDK.Configuration;

/// <summary>
/// Configuration for direct token usage without OAuth2 flow.
/// Used for testing, simple scenarios, or when tokens are managed externally.
/// </summary>
public sealed class TokenStravaClientConfiguration : StravaClientConfiguration, ITokenConfiguration
{
    /// <summary>
    /// Gets or sets the access token.
    /// </summary>
    public string? AccessToken { get; set; }

    /// <summary>
    /// Gets or sets the refresh token.
    /// </summary>
    public string? RefreshToken { get; set; }

    /// <summary>
    /// Gets or sets the token expiration time as Unix epoch timestamp.
    /// </summary>
    public long? ExpiresAt { get; set; }

    /// <summary>
    /// Gets or sets the OAuth2 client identifier, required for token refresh operations.
    /// </summary>
    public string? ClientId { get; set; }

    /// <summary>
    /// Gets or sets the OAuth2 client secret, required for token refresh operations.
    /// </summary>
    public string? ClientSecret { get; set; }

    /// <summary>
    /// Gets a value indicating whether the token is expired.
    /// </summary>
    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value <= DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    /// <summary>
    /// Gets a value indicating whether the token is near expiration (within 5 minutes).
    /// </summary>
    public bool IsNearExpiration => ExpiresAt.HasValue && ExpiresAt.Value <= DateTimeOffset.UtcNow.AddMinutes(5).ToUnixTimeSeconds();

    /// <summary>
    /// Gets the authentication provider for this configuration.
    /// </summary>
    /// <returns>The authentication provider.</returns>
    /// <exception cref="InvalidOperationException">Thrown when AccessToken is not configured.</exception>
    public override IAuthentication GetAuthentication()
    {
        if (string.IsNullOrEmpty(AccessToken))
        {
            throw new InvalidOperationException("AccessToken must be configured when using TokenStravaClientConfiguration.");
        }

        return new BearerAuthentication(AccessToken);
    }
}