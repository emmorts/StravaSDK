using System.Text.Json.Serialization;
using StravaSDK.Athletes.Models;
using StravaSDK.Segments.Models;
using StravaSDK.Gear.Models;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents an activity in the detailed representation returned by single-activity endpoints.
/// </summary>
public record DetailedActivity
{
    /// <summary>The unique identifier of the activity.</summary>
    [JsonPropertyName("id")] public long Id { get; init; }
    /// <summary>String representation of the identifier, recommended for consumers that cannot safely represent 64-bit integers.</summary>
    [JsonPropertyName("id_str")] public string IdStr { get; init; } = string.Empty;
    /// <summary>The identifier provided by the uploader of the activity.</summary>
    [JsonPropertyName("external_id")] public string? ExternalId { get; init; }
    /// <summary>The identifier of the upload that created the activity.</summary>
    [JsonPropertyName("upload_id")] public long? UploadId { get; init; }
    /// <summary>String representation of the upload identifier, recommended for consumers that cannot safely represent 64-bit integers.</summary>
    [JsonPropertyName("upload_id_str")] public string? UploadIdStr { get; init; }
    /// <summary>The athlete who performed the activity.</summary>
    [JsonPropertyName("athlete")] public MetaAthlete? Athlete { get; init; }
    /// <summary>The name of the activity.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }
    /// <summary>The distance of the activity, in metres.</summary>
    [JsonPropertyName("distance")] public decimal Distance { get; init; }
    /// <summary>The moving time of the activity, in seconds.</summary>
    [JsonPropertyName("moving_time")] public int MovingTime { get; init; }
    /// <summary>The elapsed time of the activity, in seconds.</summary>
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }
    /// <summary>The total elevation gain of the activity, in metres.</summary>
    [JsonPropertyName("total_elevation_gain")] public decimal TotalElevationGain { get; init; }
    /// <summary>The highest elevation reached during the activity, in metres.</summary>
    [JsonPropertyName("elev_high")] public decimal ElevationHigh { get; init; }
    /// <summary>The lowest elevation reached during the activity, in metres.</summary>
    [JsonPropertyName("elev_low")] public decimal ElevationLow { get; init; }
    /// <summary>The legacy activity type.</summary>
    [JsonPropertyName("type")] public ActivityType Type { get; init; }
    /// <summary>The sport type of the activity.</summary>
    [JsonPropertyName("sport_type")] public SportTypeValue SportType { get; init; }
    /// <summary>The start time of the activity in UTC.</summary>
    [JsonPropertyName("start_date")] public DateTime StartDate { get; init; }
    /// <summary>The start time of the activity in the activity's local time zone.</summary>
    [JsonPropertyName("start_date_local")] public DateTime StartDateLocal { get; init; }
    /// <summary>The time zone of the activity, for example <c>(GMT-08:00) America/Los_Angeles</c>.</summary>
    [JsonPropertyName("timezone")] public string? Timezone { get; init; }
    /// <summary>The UTC offset of the activity's start time.</summary>
    [Obsolete("Undocumented field"), JsonPropertyName("utc_offset")] public decimal UtcOffset { get; init; }
    /// <summary>The start coordinate of the activity as <c>[latitude, longitude]</c> in decimal degrees.</summary>
    [JsonPropertyName("start_latlng")] public decimal[] StartLatLng { get; init; } = [];
    /// <summary>The end coordinate of the activity as <c>[latitude, longitude]</c> in decimal degrees.</summary>
    [JsonPropertyName("end_latlng")] public decimal[] EndLatLng { get; init; } = [];
    /// <summary>The number of achievements earned on the activity.</summary>
    [JsonPropertyName("achievement_count")] public long AchievementCount { get; init; }
    /// <summary>The number of kudos the activity received.</summary>
    [JsonPropertyName("kudos_count")] public int KudosCount { get; init; }
    /// <summary>The number of comments on the activity.</summary>
    [JsonPropertyName("comment_count")] public int CommentCount { get; init; }
    /// <summary>The number of athletes on the activity.</summary>
    [JsonPropertyName("athlete_count")] public int AthleteCount { get; init; }
    /// <summary>The number of photos associated with the activity.</summary>
    [JsonPropertyName("photo_count")] public int PhotoCount { get; init; }
    /// <summary>The total number of photos associated with the activity, including photos from linked services.</summary>
    [JsonPropertyName("total_photo_count")] public int TotalPhotoCount { get; init; }
    /// <summary>The map of the activity.</summary>
    [JsonPropertyName("map")] public PolylineMap? Map { get; init; }
    /// <summary>Whether the activity was recorded on a trainer.</summary>
    [JsonPropertyName("trainer")] public bool Trainer { get; init; }
    /// <summary>Whether the activity is a commute.</summary>
    [JsonPropertyName("commute")] public bool Commute { get; init; }
    /// <summary>Whether the activity was entered manually.</summary>
    [JsonPropertyName("manual")] public bool Manual { get; init; }
    /// <summary>Whether the activity is private.</summary>
    [JsonPropertyName("private")] public bool Private { get; init; }
    /// <summary>The visibility of the activity, for example <c>everyone</c>, <c>followers_only</c> or <c>only_me</c>.</summary>
    [JsonPropertyName("visibility")] public string? Visibility { get; init; }
    /// <summary>Whether the activity has been flagged.</summary>
    [JsonPropertyName("flagged")] public bool Flagged { get; init; }
    /// <summary>Whether the activity is hidden from the athlete's home feed.</summary>
    [JsonPropertyName("hide_from_home")] public bool HideFromHome { get; init; }
    /// <summary>The workout type of the activity, such as race or long run.</summary>
    [JsonPropertyName("workout_type")] public int? WorkoutType { get; init; }
    /// <summary>The average speed of the activity, in metres per second.</summary>
    [JsonPropertyName("average_speed")] public decimal AverageSpeed { get; init; }
    /// <summary>The average cadence of the activity, in revolutions per minute.</summary>
    [JsonPropertyName("average_cadence")] public decimal? AverageCadence { get; init; }
    /// <summary>The maximum speed of the activity, in metres per second.</summary>
    [JsonPropertyName("max_speed")] public decimal MaxSpeed { get; init; }
    /// <summary>Whether the activity has heart rate data.</summary>
    [JsonPropertyName("has_heartrate")] public bool HasHeartrate { get; init; }
    /// <summary>The average heart rate of the activity, in beats per minute.</summary>
    [JsonPropertyName("average_heartrate")] public decimal? AverageHeartRate { get; init; }
    /// <summary>The maximum heart rate of the activity, in beats per minute.</summary>
    [JsonPropertyName("max_heartrate")] public decimal? MaxHeartRate { get; init; }
    /// <summary>Whether the athlete has opted out of heart rate data being shared.</summary>
    [JsonPropertyName("heartrate_opt_out")] public bool HeartrateOptOut { get; init; }
    /// <summary>Whether the option to hide heart rate data is displayed for the activity.</summary>
    [JsonPropertyName("display_hide_heartrate_option")] public bool DisplayHideHeartrateOption { get; init; }
    /// <summary>The number of personal records set on the activity.</summary>
    [JsonPropertyName("pr_count")] public int PrCount { get; init; }
    /// <summary>The suffer score of the activity.</summary>
    [JsonPropertyName("suffer_score")] public decimal? SufferScore { get; init; }
    /// <summary>Whether the authenticated athlete has kudoed the activity.</summary>
    [JsonPropertyName("has_kudoed")] public bool HasKudoed { get; init; }
    /// <summary>The identifier of the gear used for the activity.</summary>
    [JsonPropertyName("gear_id")] public string? GearId { get; init; }
    /// <summary>The tags currently applied to the activity.</summary>
    [JsonPropertyName("tags")] public string[] Tags { get; init; } = [];
    /// <summary>The gear used for the activity.</summary>
    [JsonPropertyName("gear")] public SummaryGear? Gear { get; init; }
    /// <summary>The photos associated with the activity.</summary>
    [JsonPropertyName("photos")] public PhotosSummary? Photos { get; init; }
    /// <summary>The energy expended during the activity, in kilojoules.</summary>
    [JsonPropertyName("kilojoules")] public decimal Kilojoules { get; init; }
    /// <summary>The average power of the activity, in watts.</summary>
    [JsonPropertyName("average_watts")] public decimal AverageWatts { get; init; }
    /// <summary>Whether the power values were recorded by a device rather than estimated.</summary>
    [JsonPropertyName("device_watts")] public bool DeviceWatts { get; init; }
    /// <summary>The maximum power of the activity, in watts.</summary>
    [JsonPropertyName("max_watts")] public decimal MaxWatts { get; init; }
    /// <summary>The weighted average power of the activity, in watts.</summary>
    [JsonPropertyName("weighted_average_watts")] public decimal WeightedAverageWatts { get; init; }
    /// <summary>The description of the activity.</summary>
    [JsonPropertyName("description")] public string? Description { get; init; }
    /// <summary>The calories burned during the activity, in kilocalories.</summary>
    [JsonPropertyName("calories")] public decimal Calories { get; init; }
    /// <summary>The segment efforts recorded on the activity.</summary>
    [JsonPropertyName("segment_efforts")] public DetailedSegmentEffort[] SegmentEfforts { get; init; } = [];
    /// <summary>The name of the device that recorded the activity.</summary>
    [JsonPropertyName("device_name")] public string? DeviceName { get; init; }
    /// <summary>The token used to embed the activity.</summary>
    [JsonPropertyName("embed_token")] public string? EmbedToken { get; init; }
    /// <summary>The metric splits of the activity.</summary>
    [JsonPropertyName("splits_metric")] public Split[] SplitsMetric { get; init; } = [];
    /// <summary>The standard (imperial) splits of the activity.</summary>
    [JsonPropertyName("splits_standard")] public Split[] SplitsStandard { get; init; } = [];
    /// <summary>The laps of the activity.</summary>
    [JsonPropertyName("laps")] public Lap[] Laps { get; init; } = [];
    /// <summary>The best efforts recorded on the activity.</summary>
    [JsonPropertyName("best_efforts")] public DetailedSegmentEffort[] BestEfforts { get; init; } = [];
}
