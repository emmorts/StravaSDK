using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

public record ActivityZone
{
    [JsonPropertyName("score")] public int Score { get; init; }
    [JsonPropertyName("distribution_buckets")] public IList<TimeBucket> DistributionBuckets { get; init; } = new List<TimeBucket>();
    [JsonPropertyName("type")] public string Type { get; init; } = string.Empty;
    [JsonPropertyName("sensor_based")] public bool SensorBased { get; init; }
    [JsonPropertyName("points")] public int Points { get; init; }
    [JsonPropertyName("custom_zones")] public bool CustomZones { get; init; }
    [JsonPropertyName("max")] public int Max { get; init; }
}

public record TimeBucket
{
    [JsonPropertyName("min")] public int Min { get; init; }
    [JsonPropertyName("max")] public int Max { get; init; }
    [JsonPropertyName("time")] public int Time { get; init; }
}