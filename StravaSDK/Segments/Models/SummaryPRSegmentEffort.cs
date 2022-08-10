using System.Text.Json.Serialization;

namespace StravaSDK.Segments.Models;

public record SummaryPRSegmentEffort
{
    [JsonPropertyName("pr_activity_id")] public long PrActivityId { get; init; }
    [JsonPropertyName("pr_elapsed_time")] public int PrElapsedTime { get; init; }
    [JsonPropertyName("pr_date")] public DateTime PrDate { get; init; }
    [JsonPropertyName("effort_count")] public int EffortCount { get; init; }
}