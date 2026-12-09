using System.Text.Json.Serialization;
using StravaSDK.Athletes.Models;

namespace StravaSDK.OAuth.Models;

/// <summary>
/// Represents the response returned by Strava when exchanging an authorization code for tokens.
/// </summary>
/// <remarks>
/// The refresh token does not expire and may be used to obtain new access tokens.
/// </remarks>
public record GetTokenResponse
{
    /// <summary>
    /// Gets or sets the time at which the access token expires, as a Unix timestamp in seconds since
    /// 1 January 1970 UTC.
    /// </summary>
    [JsonPropertyName("expires_at")] public long ExpiresAt { get; set; }

    /// <summary>
    /// Gets the access token expiration time as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    [JsonIgnore]
    public DateTimeOffset ExpiresAtUtc => DateTimeOffset.FromUnixTimeSeconds(ExpiresAt);

    /// <summary>
    /// Gets or sets the remaining lifetime of the access token, in seconds, at the time the response was issued.
    /// </summary>
    [JsonPropertyName("expires_in")] public int ExpiresIn { get; set; }

    /// <summary>
    /// Gets or sets the access token used to authorize Strava API requests.
    /// </summary>
    [JsonPropertyName("access_token")] public required string AccessToken { get; set; }

    /// <summary>
    /// Gets or sets the refresh token used to obtain a new access token after the current one expires.
    /// </summary>
    [JsonPropertyName("refresh_token")] public required string RefreshToken { get; set; }

    /// <summary>
    /// Gets or sets the athlete who authorized the application, when Strava includes it in the response.
    /// </summary>
    [JsonPropertyName("athlete")] public SummaryAthlete? Athlete { get; set; }

    /// <summary>
    /// Gets or sets the space-delimited list of scopes granted by the athlete.
    /// </summary>
    [JsonPropertyName("scope")] public required string Scope { get; set; }
}
