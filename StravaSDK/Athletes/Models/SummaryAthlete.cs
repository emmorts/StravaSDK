using System.Text.Json.Serialization;

namespace StravaSDK.Athletes.Models;

public record SummaryAthlete
{
    [JsonPropertyName("id")] public long Id { get; init; }
    [JsonPropertyName("resource_state")] public int ResourceState { get; init; }
    [JsonPropertyName("firstname")] public string FirstName { get; init; }
    [JsonPropertyName("lastname")] public string LastName { get; init; }
    [JsonPropertyName("profile_medium")] public string ProfileMedium { get; init; }
    [JsonPropertyName("profile")] public string Profile { get; init; }
    [JsonPropertyName("city")] public string City { get; init; }
    [JsonPropertyName("state")] public string State { get; init; }
    [JsonPropertyName("country")] public string Country { get; init; }
    [JsonPropertyName("sex")] public string Sex { get; init; }
    [JsonPropertyName("premium")] public bool Premium { get; init; }
    [JsonPropertyName("summit")] public bool Summit { get; init; }
    [JsonPropertyName("created_at")] public DateTime CreatedAt { get; init; }
    [JsonPropertyName("updated_at")] public DateTime UpdatedAt { get; init; }
}