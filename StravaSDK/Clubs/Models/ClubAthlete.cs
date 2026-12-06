using System.Text.Json.Serialization;

namespace StravaSDK.Clubs.Models;

/// <summary>
/// Representation of a club athlete.
/// </summary>
public record ClubAthlete
{
    [JsonPropertyName("id")] public long Id { get; init; }
    /// <summary>String representation of the identifier, recommended for consumers that cannot safely represent 64-bit integers.</summary>
    [JsonPropertyName("id_str")] public string IdStr { get; init; } = string.Empty;
    [JsonPropertyName("resource_state")] public int ResourceState { get; init; }
    [JsonPropertyName("firstname")] public string FirstName { get; init; } = string.Empty;
    [JsonPropertyName("lastname")] public string LastName { get; init; } = string.Empty;
    [JsonPropertyName("profile_medium")] public string ProfileMedium { get; init; } = string.Empty;
    [JsonPropertyName("profile")] public string Profile { get; init; } = string.Empty;
    [JsonPropertyName("city")] public string City { get; init; } = string.Empty;
    [JsonPropertyName("state")] public string State { get; init; } = string.Empty;
    [JsonPropertyName("country")] public string Country { get; init; } = string.Empty;
    [JsonPropertyName("sex")] public string Sex { get; init; } = string.Empty;
    [JsonPropertyName("premium")] public bool Premium { get; init; }
    [JsonPropertyName("summit")] public bool Summit { get; init; }
    [JsonPropertyName("created_at")] public DateTime CreatedAt { get; init; }
    [JsonPropertyName("updated_at")] public DateTime UpdatedAt { get; init; }
    [JsonPropertyName("membership")] public string Membership { get; init; } = string.Empty;
    [JsonPropertyName("admin")] public bool Admin { get; init; }
    [JsonPropertyName("owner")] public bool Owner { get; init; }
}