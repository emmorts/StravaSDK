namespace StravaSDK.Configuration;

/// <summary>
/// Interface for configurations that support direct token access.
/// </summary>
public interface ITokenConfiguration
{
    /// <summary>
    /// Gets or sets the access token.
    /// </summary>
    string? AccessToken { get; set; }
}