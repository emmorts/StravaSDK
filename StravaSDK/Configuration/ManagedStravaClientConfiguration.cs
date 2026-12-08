using StravaSDK.Authentication;
using StravaSDK.Clients;

namespace StravaSDK.Configuration;

/// <summary>
/// Configuration for a Strava client with managed token refresh capabilities.
/// </summary>
public sealed class ManagedStravaClientConfiguration : IStravaConfiguration, IOAuth2Configuration, ITokenConfiguration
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
    /// Gets or sets the access token for temporary authentication.
    /// </summary>
    public string? AccessToken { get; set; }

    /// <summary>
    /// Gets or sets the refresh token used for automatic token refresh.
    /// </summary>
    public string? RefreshToken { get; set; }

    /// <summary>
    /// Gets or sets the token expiration time as Unix epoch timestamp.
    /// </summary>
    public long? ExpiresAt { get; set; }

    /// <summary>
    /// Gets or sets the base URL used for Strava API requests.
    /// </summary>
    public string ApiBaseUrl { get; set; } = StravaClientConfiguration.DefaultApiBaseUrl;

    /// <inheritdoc />
    public string? RedirectUri { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of requests per 15-minute window enforced by the client.
    /// Defaults to 100.
    /// </summary>
    public int? RequestsPerFifteenMinutes { get; set; } = 100;

    /// <summary>
    /// Gets or sets the maximum number of requests per day enforced by the client.
    /// Defaults to 1000.
    /// </summary>
    public int? RequestsPerDay { get; set; } = 1000;

    /// <inheritdoc />
    public StravaResilienceOptions ResilienceOptions { get; } = new();

    /// <summary>
    /// Gets a bearer-token authentication provider for the configured <see cref="AccessToken"/>.
    /// </summary>
    /// <returns>The authentication provider.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="AccessToken"/> is not configured.</exception>
    public IAuthentication GetAuthentication()
    {
        if (!string.IsNullOrEmpty(AccessToken))
        {
            return new BearerAuthentication(AccessToken);
        }

        throw new InvalidOperationException("AccessToken must be configured when using GetAuthentication(). For automatic token management, use the configured HTTP client instead.");
    }
}