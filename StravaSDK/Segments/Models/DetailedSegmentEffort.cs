using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;

namespace StravaSDK.Segments.Models;

/// <summary>
/// Represents an athlete's effort on a segment, together with the activity and athlete that produced it and its leaderboard ranks.
/// </summary>
public record DetailedSegmentEffort
{
    /// <summary>
    /// The unique identifier of the segment effort.
    /// </summary>
    [JsonPropertyName("id")] public long Id { get; init; }

    /// <summary>
    /// The identifier of the activity that contains this effort.
    /// </summary>
    [JsonPropertyName("activity_id")] public long ActivityId { get; init; }

    /// <summary>
    /// The effort's elapsed time in seconds, including any stopped time.
    /// </summary>
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }

    /// <summary>
    /// The time at which the effort started.
    /// </summary>
    [JsonPropertyName("start_date")] public DateTime StartDate { get; init; }

    /// <summary>
    /// The time at which the effort started in the activity's local time zone.
    /// </summary>
    [JsonPropertyName("start_date_local")] public DateTime StartDateLocal { get; init; }

    /// <summary>
    /// The distance covered by the effort in meters.
    /// </summary>
    [JsonPropertyName("distance")] public decimal Distance { get; init; }

    /// <summary>
    /// Whether the effort is the current KOM/QOM (fastest overall) on the segment.
    /// </summary>
    [JsonPropertyName("is_kom")] public bool IsKom { get; init; }

    /// <summary>
    /// The name of the segment effort.
    /// </summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>
    /// The activity containing the effort.
    /// </summary>
    [JsonPropertyName("activity")] public MetaActivity Activity { get; init; } = new();

    /// <summary>
    /// The athlete who recorded the effort.
    /// </summary>
    [JsonPropertyName("athlete")] public MetaAthlete Athlete { get; init; } = new();

    /// <summary>
    /// The effort's moving time in seconds, excluding stopped time.
    /// </summary>
    [JsonPropertyName("moving_time")] public int MovingTime { get; init; }

    /// <summary>
    /// The index of the effort's first sample in the activity's streams.
    /// </summary>
    [JsonPropertyName("start_index")] public int StartIndex { get; init; }

    /// <summary>
    /// The index of the effort's last sample in the activity's streams.
    /// </summary>
    [JsonPropertyName("end_index")] public int EndIndex { get; init; }

    /// <summary>
    /// The effort's average cadence.
    /// </summary>
    [JsonPropertyName("average_cadence")] public decimal AverageCadence { get; init; }

    /// <summary>
    /// The effort's average power in watts.
    /// </summary>
    [JsonPropertyName("average_watts")] public decimal AverageWatts { get; init; }

    /// <summary>
    /// Whether the power figures were recorded by a device rather than estimated by Strava.
    /// </summary>
    [JsonPropertyName("device_watts")] public bool DeviceWatts { get; init; }

    /// <summary>
    /// The effort's average heart rate in beats per minute.
    /// </summary>
    [JsonPropertyName("average_heartrate")] public decimal AverageHeartrate { get; init; }

    /// <summary>
    /// The effort's maximum heart rate in beats per minute.
    /// </summary>
    [JsonPropertyName("max_heartrate")] public decimal MaxHeartrate { get; init; }

    /// <summary>
    /// The segment the effort belongs to.
    /// </summary>
    [JsonPropertyName("segment")] public SummarySegment Segment { get; init; } = new();

    /// <summary>
    /// The effort's rank on the segment's KOM/QOM leaderboard, when it places in the top ranks; otherwise <c>null</c>.
    /// </summary>
    [JsonPropertyName("kom_rank")] public int? KomRank { get; init; }

    /// <summary>
    /// The effort's rank among the authenticated athlete's efforts on the segment, when it places in the top ranks; otherwise <c>null</c>.
    /// </summary>
    [JsonPropertyName("pr_rank")] public int? PrRank { get; init; }

    /// <summary>
    /// Whether the effort is hidden from segment leaderboards.
    /// </summary>
    [JsonPropertyName("hidden")] public bool Hidden { get; init; }
}
