using StravaSDK.Authentication;
using StravaSDK.Clients;

namespace StravaSDK.Configuration;

/// <summary>
/// Base configuration for Strava clients with common settings.
/// </summary>
public abstract class StravaClientConfiguration : IStravaConfiguration
{
    /// <summary>
    /// The default Strava API base URL.
    /// </summary>
    public const string DefaultApiBaseUrl = "https://www.strava.com/api/v3/";

    /// <summary>
    /// Gets or sets the base URL used for Strava API requests.
    /// </summary>
    public string ApiBaseUrl { get; set; } = DefaultApiBaseUrl;

    /// <inheritdoc />
    public string? RedirectUri { get; set; }

    /// <inheritdoc />
    public int? RequestsPerFifteenMinutes { get; set; } = 100;

    /// <inheritdoc />
    public int? RequestsPerDay { get; set; } = 1000;

    /// <inheritdoc />
    public StravaResilienceOptions ResilienceOptions { get; } = new();

    /// <summary>
    /// Gets the authentication provider for this configuration.
    /// </summary>
    /// <returns>The authentication provider.</returns>
    public abstract IAuthentication GetAuthentication();
}