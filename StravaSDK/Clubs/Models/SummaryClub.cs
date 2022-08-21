using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;

namespace StravaSDK.Clubs.Models;

public record SummaryClub
{
    [JsonPropertyName("id")] public long Id { get; init; }
    [JsonPropertyName("resource_state")] public int ResourceState { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; }
    [JsonPropertyName("profile_medium")] public string ProfileMedium { get; init; }
    [JsonPropertyName("cover_photo")] public string CoverPhoto { get; init; }
    [JsonPropertyName("cover_photo_small")] public string CoverPhotoSmall { get; init; }
    [JsonPropertyName("sport_type")] public string SportType { get; init; }
    [JsonPropertyName("city")] public string City { get; init; }
    [JsonPropertyName("state")] public string State { get; init; }
    [JsonPropertyName("country")] public string Country { get; init; }
    [JsonPropertyName("private")] public bool Private { get; init; }
    [JsonPropertyName("member_count")] public int MemberCount { get; init; }
    [JsonPropertyName("featured")] public bool Featured { get; init; }
    [JsonPropertyName("verified")] public bool Verified { get; init; }
    [JsonPropertyName("url")] public string Url { get; init; }
    [JsonPropertyName("activity_types"), JsonConverter(typeof(JsonStringEnumConverter))] public ActivityType ActivityTypes { get; init; }
    
}