using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;

namespace StravaSDK.Segments.Models;

public record DetailedSegmentEffort
{
    [JsonPropertyName("id")] public long Id { get; init; }
    [JsonPropertyName("activity_id")] public long ActivityId { get; init; }
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }
    [JsonPropertyName("start_date")] public DateTime StartDate { get; init; }
    [JsonPropertyName("start_date_local")] public DateTime StartDateLocal { get; init; }
    [JsonPropertyName("distance")] public decimal Distance { get; init; }
    [JsonPropertyName("is_kom")] public bool IsKom { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;
    [JsonPropertyName("activity")] public MetaActivity Activity { get; init; } = new();
    [JsonPropertyName("athlete")] public MetaAthlete Athlete { get; init; } = new();
    [JsonPropertyName("moving_time")] public int MovingTime { get; init; }
    [JsonPropertyName("start_index")] public int StartIndex { get; init; }
    [JsonPropertyName("end_index")] public int EndIndex { get; init; }
    [JsonPropertyName("average_cadence")] public decimal AverageCadence { get; init; }
    [JsonPropertyName("average_watts")] public decimal AverageWatts { get; init; }
    [JsonPropertyName("device_watts")] public bool DeviceWatts { get; init; }
    [JsonPropertyName("average_heartrate")] public decimal AverageHeartrate { get; init; }
    [JsonPropertyName("max_heartrate")] public decimal MaxHeartrate { get; init; }
    [JsonPropertyName("segment")] public SummarySegment Segment { get; init; } = new();
    [JsonPropertyName("kom_rank")] public int? KomRank { get; init; }
    [JsonPropertyName("pr_rank")] public int? PrRank { get; init; }
    [JsonPropertyName("hidden")] public bool Hidden { get; init; }
}