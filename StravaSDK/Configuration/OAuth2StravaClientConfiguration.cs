using StravaSDK.Authentication;

namespace StravaSDK.Configuration;

/// <summary>
/// Configuration for OAuth2 flow with client credentials.
/// Used when implementing the full OAuth2 authorization code flow.
/// </summary>
public sealed class OAuth2StravaClientConfiguration : StravaClientConfiguration, IOAuth2Configuration
{
    /// <summary>
    /// Gets or sets the OAuth2 client identifier.
    /// </summary>
    public string? ClientId { get; set; }

    /// <summary>
    /// Gets or sets the OAuth2 client secret.
    /// </summary>
    public string? ClientSecret { get; set; }

    /// <summary>
    /// Gets the authentication provider for this configuration.
    /// OAuth2 configurations require token management and cannot provide authentication directly.
    /// </summary>
    /// <returns>The authentication provider.</returns>
    /// <exception cref="InvalidOperationException">Always thrown as OAuth2 configuration requires token management.</exception>
    public override IAuthentication GetAuthentication()
    {
        throw new InvalidOperationException("OAuth2 configuration requires token management. Use the configured HTTP client or token manager instead.");
    }
}