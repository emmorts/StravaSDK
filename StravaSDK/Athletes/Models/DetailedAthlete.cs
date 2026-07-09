using System.Text.Json.Serialization;
using StravaSDK.Clubs;
using StravaSDK.Clubs.Models;
using StravaSDK.Gear;
using StravaSDK.Gear.Models;

namespace StravaSDK.Athletes.Models;

/// <summary>
/// Represents a detailed athlete with complete profile information.
/// </summary>
public record DetailedAthlete : SummaryAthlete
{
    /// <summary>
    /// The number of followers for the athlete.
    /// </summary>
    [JsonPropertyName("follower_count")] public int FollowerCount { get; init; }
    /// <summary>
    /// The number of friends for the athlete.
    /// </summary>
    [JsonPropertyName("friend_count")] public int FriendCount { get; init; }
    /// <summary>
    /// The athlete's preferred measurement system (feet or meters).
    /// </summary>
    [JsonPropertyName("measurement_preference")] public string? MeasurementPreference { get; init; }
    /// <summary>
    /// The athlete's functional threshold power (FTP) in watts.
    /// </summary>
    [JsonPropertyName("ftp")] public int? Ftp { get; init; }
    /// <summary>
    /// The athlete's weight in kilograms.
    /// </summary>
    [JsonPropertyName("weight")] public decimal? Weight { get; init; }
    /// <summary>
    /// The athlete's bikes.
    /// </summary>
    [JsonPropertyName("bikes")] public List<SummaryGear> Bikes { get; init; } = [];
    /// <summary>
    /// The athlete's shoes.
    /// </summary>
    [JsonPropertyName("shoes")] public List<SummaryGear> Shoes { get; init; } = [];
    /// <summary>
    /// The athlete's clubs.
    /// </summary>
    [JsonPropertyName("clubs")] public List<SummaryClub> Clubs { get; init; } = [];
}