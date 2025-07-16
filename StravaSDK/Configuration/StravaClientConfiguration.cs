using StravaSDK.Authentication;

namespace StravaSDK.Configuration;

/// <summary>
/// Base configuration for Strava clients with common settings.
/// </summary>
public abstract class StravaClientConfiguration : IStravaConfiguration
{
    /// <inheritdoc />
    public string? RedirectUri { get; set; }

    /// <inheritdoc />
    public int? RequestsPerFifteenMinutes { get; set; } = 100;

    /// <inheritdoc />
    public int? RequestsPerDay { get; set; } = 1000;

    /// <summary>
    /// Gets the authentication provider for this configuration.
    /// </summary>
    /// <returns>The authentication provider.</returns>
    public abstract IAuthentication GetAuthentication();
}