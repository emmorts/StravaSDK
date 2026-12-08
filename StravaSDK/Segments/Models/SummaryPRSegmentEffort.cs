using System.Text.Json.Serialization;

namespace StravaSDK.Segments.Models;

/// <summary>
/// Represents the authenticated athlete's personal record effort on a segment.
/// </summary>
public record SummaryPRSegmentEffort
{
    /// <summary>
    /// The identifier of the activity containing the personal record effort.
    /// </summary>
    [JsonPropertyName("pr_activity_id")] public long PrActivityId { get; init; }

    /// <summary>
    /// The elapsed time of the personal record effort in seconds.
    /// </summary>
    [JsonPropertyName("pr_elapsed_time")] public int PrElapsedTime { get; init; }

    /// <summary>
    /// The date on which the personal record effort was recorded.
    /// </summary>
    [JsonPropertyName("pr_date")] public DateTime PrDate { get; init; }

    /// <summary>
    /// The number of the authenticated athlete's efforts on the segment.
    /// </summary>
    [JsonPropertyName("effort_count")] public int EffortCount { get; init; }
}
