using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;

namespace StravaSDK.Clubs.Models;

/// <summary>
/// Detailed representation of a club.
/// </summary>
public record DetailedClub
{
    [JsonPropertyName("id")] public long Id { get; init; }
    [JsonPropertyName("resource_state")] public int ResourceState { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;
    [JsonPropertyName("profile_medium")] public string ProfileMedium { get; init; } = string.Empty;
    [JsonPropertyName("cover_photo")] public string CoverPhoto { get; init; } = string.Empty;
    [JsonPropertyName("cover_photo_small")] public string CoverPhotoSmall { get; init; } = string.Empty;
    [JsonPropertyName("sport_type")] public string SportType { get; init; } = string.Empty;
    [JsonPropertyName("city")] public string City { get; init; } = string.Empty;
    [JsonPropertyName("state")] public string State { get; init; } = string.Empty;
    [JsonPropertyName("country")] public string Country { get; init; } = string.Empty;
    [JsonPropertyName("private")] public bool Private { get; init; }
    [JsonPropertyName("member_count")] public int MemberCount { get; init; }
    [JsonPropertyName("featured")] public bool Featured { get; init; }
    [JsonPropertyName("verified")] public bool Verified { get; init; }
    [JsonPropertyName("url")] public string Url { get; init; } = string.Empty;
    [JsonPropertyName("activity_types")] public IList<ActivityType> ActivityTypes { get; init; } = new List<ActivityType>();
    [JsonPropertyName("description")] public string Description { get; init; } = string.Empty;
    [JsonPropertyName("club_type")] public string ClubType { get; init; } = string.Empty;
    [JsonPropertyName("following_count")] public int FollowingCount { get; init; }
    [JsonPropertyName("membership")] public string Membership { get; init; } = string.Empty;
    [JsonPropertyName("admin")] public bool Admin { get; init; }
    [JsonPropertyName("owner")] public bool Owner { get; init; }
}