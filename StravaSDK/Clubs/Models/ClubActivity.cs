using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;

namespace StravaSDK.Clubs.Models;

/// <summary>
/// Representation of a club activity.
/// </summary>
public record ClubActivity
{
    [JsonPropertyName("id")] public long Id { get; init; }
    /// <summary>String representation of the identifier, recommended for consumers that cannot safely represent 64-bit integers.</summary>
    [JsonPropertyName("id_str")] public string IdStr { get; init; } = string.Empty;
    [JsonPropertyName("resource_state")] public int ResourceState { get; init; }
    [JsonPropertyName("external_id")] public string ExternalId { get; init; } = string.Empty;
    [JsonPropertyName("upload_id")] public long UploadId { get; init; }
    [JsonPropertyName("athlete")] public MetaAthlete Athlete { get; init; } = new();
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;
    [JsonPropertyName("distance")] public decimal Distance { get; init; }
    [JsonPropertyName("moving_time")] public int MovingTime { get; init; }
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }
    [JsonPropertyName("total_elevation_gain")] public decimal TotalElevationGain { get; init; }
    [JsonPropertyName("type")] public ActivityType Type { get; init; }
    [JsonPropertyName("sport_type")] public SportTypeValue SportType { get; init; }
    [JsonPropertyName("workout_type")] public int? WorkoutType { get; init; }
    [JsonPropertyName("start_date")] public DateTime StartDate { get; init; }
    [JsonPropertyName("start_date_local")] public DateTime StartDateLocal { get; init; }
    [JsonPropertyName("timezone")] public string Timezone { get; init; } = string.Empty;
    [JsonPropertyName("utc_offset")] public decimal UtcOffset { get; init; }
    [JsonPropertyName("start_latlng")] public decimal[] StartLatLng { get; init; } = [];
    [JsonPropertyName("end_latlng")] public decimal[] EndLatLng { get; init; } = [];
    [JsonPropertyName("achievement_count")] public int AchievementCount { get; init; }
    [JsonPropertyName("kudos_count")] public int KudosCount { get; init; }
    [JsonPropertyName("comment_count")] public int CommentCount { get; init; }
    [JsonPropertyName("athlete_count")] public int AthleteCount { get; init; }
    [JsonPropertyName("photo_count")] public int PhotoCount { get; init; }
    [JsonPropertyName("map")] public PolylineMap Map { get; init; } = new();
    [JsonPropertyName("trainer")] public bool Trainer { get; init; }
    [JsonPropertyName("commute")] public bool Commute { get; init; }
    [JsonPropertyName("manual")] public bool Manual { get; init; }
    [JsonPropertyName("private")] public bool Private { get; init; }
    [JsonPropertyName("visibility")] public string Visibility { get; init; } = string.Empty;
    [JsonPropertyName("flagged")] public bool Flagged { get; init; }
    [JsonPropertyName("gear_id")] public string GearId { get; init; } = string.Empty;
    [JsonPropertyName("from_accepted_tag")] public bool FromAcceptedTag { get; init; }
    [JsonPropertyName("upload_id_str")] public string UploadIdStr { get; init; } = string.Empty;
    [JsonPropertyName("average_speed")] public decimal AverageSpeed { get; init; }
    [JsonPropertyName("max_speed")] public decimal MaxSpeed { get; init; }
    [JsonPropertyName("average_cadence")] public decimal AverageCadence { get; init; }
    [JsonPropertyName("average_temp")] public decimal AverageTemp { get; init; }
    [JsonPropertyName("average_watts")] public decimal AverageWatts { get; init; }
    [JsonPropertyName("weighted_average_watts")] public decimal WeightedAverageWatts { get; init; }
    [JsonPropertyName("kilojoules")] public decimal Kilojoules { get; init; }
    [JsonPropertyName("device_watts")] public bool DeviceWatts { get; init; }
    [JsonPropertyName("has_heartrate")] public bool HasHeartrate { get; init; }
    [JsonPropertyName("average_heartrate")] public decimal AverageHeartrate { get; init; }
    [JsonPropertyName("max_heartrate")] public decimal MaxHeartrate { get; init; }
    [JsonPropertyName("heartrate_opt_out")] public bool HeartrateOptOut { get; init; }
    [JsonPropertyName("display_hide_heartrate_option")] public bool DisplayHideHeartrateOption { get; init; }
    [JsonPropertyName("elev_high")] public decimal ElevHigh { get; init; }
    [JsonPropertyName("elev_low")] public decimal ElevLow { get; init; }
    [JsonPropertyName("pr_count")] public int PrCount { get; init; }
    [JsonPropertyName("total_photo_count")] public int TotalPhotoCount { get; init; }
    [JsonPropertyName("has_kudoed")] public bool HasKudoed { get; init; }
}