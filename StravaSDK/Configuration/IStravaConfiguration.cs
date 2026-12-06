using StravaSDK.Authentication;
using StravaSDK.Clients;

namespace StravaSDK.Configuration;

/// <summary>
/// Base interface for all Strava client configurations.
/// </summary>
public interface IStravaConfiguration
{
    /// <summary>
    /// Gets or sets the redirect URI for OAuth2 flow.
    /// </summary>
    string? RedirectUri { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of requests per 15 minutes.
    /// </summary>
    int? RequestsPerFifteenMinutes { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of requests per day.
    /// </summary>
    int? RequestsPerDay { get; set; }

    /// <summary>
    /// Gets the base URL used for Strava API requests.
    /// </summary>
    string ApiBaseUrl => StravaClientConfiguration.DefaultApiBaseUrl;

    /// <summary>
    /// Gets the resilience options for this configuration.
    /// </summary>
    StravaResilienceOptions ResilienceOptions { get; }

    /// <summary>
    /// Gets the authentication provider for this configuration.
    /// </summary>
    /// <returns>The authentication provider.</returns>
    IAuthentication GetAuthentication();
}