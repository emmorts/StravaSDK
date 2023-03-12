using System.Text.Json.Serialization;
using StravaSDK.Clubs;
using StravaSDK.Clubs.Models;
using StravaSDK.Gear;
using StravaSDK.Gear.Models;

namespace StravaSDK.Athletes.Models;

public record DetailedAthlete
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
    [JsonPropertyName("summit")] public bool Summit { get; init; }
    [JsonPropertyName("created_at")] public DateTime CreatedAt { get; init; }
    [JsonPropertyName("updated_at")] public DateTime UpdatedAt { get; init; }
    [JsonPropertyName("follower_count")] public int FollowerCount { get; init; }
    [JsonPropertyName("friend_count")] public int FriendCount { get; init; }
    [JsonPropertyName("measurement_preference")] public string MeasurementPreference { get; init; }
    [JsonPropertyName("ftp")] public int? Ftp { get; init; }
    [JsonPropertyName("weight")] public decimal? Weight { get; init; }
    [JsonPropertyName("bikes")] public List<SummaryGear> Bikes { get; init; }
    [JsonPropertyName("shoes")] public List<SummaryGear> Shoes { get; init; }
    [JsonPropertyName("clubs")] public List<SummaryClub> Clubs { get; init; }
}