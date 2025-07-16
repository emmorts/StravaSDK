namespace StravaSDK.Configuration;

/// <summary>
/// Interface for configurations that support OAuth2 properties.
/// </summary>
public interface IOAuth2Configuration
{
    /// <summary>
    /// Gets or sets the OAuth2 client identifier.
    /// </summary>
    string? ClientId { get; set; }

    /// <summary>
    /// Gets or sets the OAuth2 client secret.
    /// </summary>
    string? ClientSecret { get; set; }
}