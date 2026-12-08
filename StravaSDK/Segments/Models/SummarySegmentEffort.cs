using System.Text.Json.Serialization;

namespace StravaSDK.Segments.Models;

/// <summary>
/// Represents a summary of an athlete's effort on a segment.
/// </summary>
public record SummarySegmentEffort
{
    /// <summary>
    /// The unique identifier of the segment effort.
    /// </summary>
    [JsonPropertyName("id")] public long Id { get; init; }

    /// <summary>
    /// The identifier of the activity that contains the effort.
    /// </summary>
    [JsonPropertyName("activity_id")] public long ActivityId { get; init; }

    /// <summary>
    /// The effort's elapsed time in seconds.
    /// </summary>
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }

    /// <summary>
    /// The distance covered by the effort in meters.
    /// </summary>
    [JsonPropertyName("distance")] public decimal Distance { get; init; }

    /// <summary>
    /// The time at which the effort started.
    /// </summary>
    [JsonPropertyName("start_date")] public DateTime StartDate { get; init; }

    /// <summary>
    /// The time at which the effort started in the activity's local time zone.
    /// </summary>
    [JsonPropertyName("start_date_local")] public DateTime StartDateLocal { get; init; }

    /// <summary>
    /// Whether the effort is the current KOM/QOM (fastest overall) on the segment.
    /// </summary>
    [JsonPropertyName("is_kom")] public bool IsKom { get; init; }
}
