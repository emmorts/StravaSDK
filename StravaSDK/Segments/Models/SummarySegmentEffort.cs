using System.Text.Json.Serialization;

namespace StravaSDK.Segments.Models;

public record SummarySegmentEffort
{
    [JsonPropertyName("id")] public long Id { get; init; }
    [JsonPropertyName("activity_id")] public long ActivityId { get; init; }
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }
    [JsonPropertyName("distance")] public decimal Distance { get; init; }
    [JsonPropertyName("start_date")] public DateTime StartDate { get; init; }
    [JsonPropertyName("start_date_local")] public DateTime StartDateLocal { get; init; }
    [JsonPropertyName("is_kom")] public bool IsKom { get; init; }
}