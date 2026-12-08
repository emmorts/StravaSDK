using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;

namespace StravaSDK.Clubs.Models;

/// <summary>
/// Detailed representation of a club, including membership-specific information for the authenticated athlete.
/// </summary>
public record DetailedClub
{
    /// <summary>
    /// The club's unique identifier.
    /// </summary>
    [JsonPropertyName("id")] public long Id { get; init; }

    /// <summary>
    /// The resource state of the club.
    /// </summary>
    [JsonPropertyName("resource_state")] public int ResourceState { get; init; }

    /// <summary>
    /// The club's name.
    /// </summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>
    /// URL to the club's medium profile photo.
    /// </summary>
    [JsonPropertyName("profile_medium")] public string ProfileMedium { get; init; } = string.Empty;

    /// <summary>
    /// URL to the club's cover photo.
    /// </summary>
    [JsonPropertyName("cover_photo")] public string CoverPhoto { get; init; } = string.Empty;

    /// <summary>
    /// URL to a small version of the club's cover photo.
    /// </summary>
    [JsonPropertyName("cover_photo_small")] public string CoverPhotoSmall { get; init; } = string.Empty;

    /// <summary>
    /// The club's primary sport type.
    /// </summary>
    [JsonPropertyName("sport_type")] public string SportType { get; init; } = string.Empty;

    /// <summary>
    /// The city in which the club is located.
    /// </summary>
    [JsonPropertyName("city")] public string City { get; init; } = string.Empty;

    /// <summary>
    /// The state or geographical region in which the club is located.
    /// </summary>
    [JsonPropertyName("state")] public string State { get; init; } = string.Empty;

    /// <summary>
    /// The country in which the club is located.
    /// </summary>
    [JsonPropertyName("country")] public string Country { get; init; } = string.Empty;

    /// <summary>
    /// Whether the club is private.
    /// </summary>
    [JsonPropertyName("private")] public bool Private { get; init; }

    /// <summary>
    /// The number of members in the club.
    /// </summary>
    [JsonPropertyName("member_count")] public int MemberCount { get; init; }

    /// <summary>
    /// Whether the club is featured.
    /// </summary>
    [JsonPropertyName("featured")] public bool Featured { get; init; }

    /// <summary>
    /// Whether the club is verified.
    /// </summary>
    [JsonPropertyName("verified")] public bool Verified { get; init; }

    /// <summary>
    /// The club's URL on Strava.
    /// </summary>
    [JsonPropertyName("url")] public string Url { get; init; } = string.Empty;

    /// <summary>
    /// The activity types supported by the club.
    /// </summary>
    [JsonPropertyName("activity_types")] public IList<ActivityType> ActivityTypes { get; init; } = new List<ActivityType>();

    /// <summary>
    /// The club's description.
    /// </summary>
    [JsonPropertyName("description")] public string Description { get; init; } = string.Empty;

    /// <summary>
    /// The club's type.
    /// </summary>
    [JsonPropertyName("club_type")] public string ClubType { get; init; } = string.Empty;

    /// <summary>
    /// The number of athletes in the club that the authenticated athlete follows.
    /// </summary>
    [JsonPropertyName("following_count")] public int FollowingCount { get; init; }

    /// <summary>
    /// The authenticated athlete's membership status in the club.
    /// </summary>
    [JsonPropertyName("membership")] public string Membership { get; init; } = string.Empty;

    /// <summary>
    /// Whether the authenticated athlete is an administrator of the club.
    /// </summary>
    [JsonPropertyName("admin")] public bool Admin { get; init; }

    /// <summary>
    /// Whether the authenticated athlete is the owner of the club.
    /// </summary>
    [JsonPropertyName("owner")] public bool Owner { get; init; }
}