using System.Text.Json.Serialization;

namespace StravaSDK.Athletes.Models;

/// <summary>
/// Represents a summary athlete with basic profile information.
/// </summary>
public record SummaryAthlete : MetaAthlete
{
    /// <summary>
    /// The athlete's first name.
    /// </summary>
    [JsonPropertyName("firstname")] public string? FirstName { get; init; }
    /// <summary>
    /// The athlete's last name.
    /// </summary>
    [JsonPropertyName("lastname")] public string? LastName { get; init; }
    /// <summary>
    /// URL to a 62x62 pixel profile picture.
    /// </summary>
    [JsonPropertyName("profile_medium")] public string? ProfileMedium { get; init; }
    /// <summary>
    /// URL to a 124x124 pixel profile picture.
    /// </summary>
    [JsonPropertyName("profile")] public string? Profile { get; init; }
    /// <summary>
    /// The athlete's city.
    /// </summary>
    [JsonPropertyName("city")] public string? City { get; init; }
    /// <summary>
    /// The athlete's state or geographical region.
    /// </summary>
    [JsonPropertyName("state")] public string? State { get; init; }
    /// <summary>
    /// The athlete's country.
    /// </summary>
    [JsonPropertyName("country")] public string? Country { get; init; }
    /// <summary>
    /// The athlete's sex (M or F).
    /// </summary>
    [JsonPropertyName("sex")] public string? Sex { get; init; }
    /// <summary>
    /// Whether the athlete is a premium member.
    /// </summary>
    [JsonPropertyName("premium")] public bool Premium { get; init; }
    /// <summary>
    /// Whether the athlete has Strava Summit.
    /// </summary>
    [JsonPropertyName("summit")] public bool Summit { get; init; }
    /// <summary>
    /// The time at which the athlete was created.
    /// </summary>
    [JsonPropertyName("created_at")] public DateTime CreatedAt { get; init; }
    /// <summary>
    /// The time at which the athlete was last updated.
    /// </summary>
    [JsonPropertyName("updated_at")] public DateTime UpdatedAt { get; init; }
}