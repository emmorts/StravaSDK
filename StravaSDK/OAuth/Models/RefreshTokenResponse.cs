using System.Text.Json.Serialization;

namespace StravaSDK.OAuth.Models;

/// <summary>
/// Represents the response returned by Strava when refreshing an access token.
/// </summary>
public record RefreshTokenResponse
{
    /// <summary>
    /// Gets the token type, typically <c>Bearer</c>.
    /// </summary>
    [JsonPropertyName("token_type")] public required string TokenType { get; init; }

    /// <summary>
    /// Gets the newly issued access token.
    /// </summary>
    [JsonPropertyName("access_token")] public required string AccessToken { get; init; }

    /// <summary>
    /// Gets the refresh token to use for the next refresh.
    /// </summary>
    /// <remarks>
    /// Strava may return a rotated refresh token; always persist the value from the latest response.
    /// </remarks>
    [JsonPropertyName("refresh_token")] public required string RefreshToken { get; init; }

    /// <summary>
    /// Gets the time at which the access token expires, as a Unix timestamp in seconds since
    /// 1 January 1970 UTC.
    /// </summary>
    [JsonPropertyName("expires_at")] public long ExpiresAt { get; init; }

    /// <summary>
    /// Gets the access token expiration time as a UTC <see cref="DateTimeOffset"/>.
    /// </summary>
    [JsonIgnore]
    public DateTimeOffset ExpiresAtUtc => DateTimeOffset.FromUnixTimeSeconds(ExpiresAt);

    /// <summary>
    /// Gets the remaining lifetime of the access token, in seconds, at the time the response was issued.
    /// </summary>
    [JsonPropertyName("expires_in")] public int ExpiresIn { get; init; }

    /// <summary>
    /// Gets the comma-separated list of scopes granted to the token.
    /// </summary>
    [JsonPropertyName("scope")] public required string Scope { get; init; }
}
