using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents a training zone distribution for an activity, such as heart rate or power zones.
/// </summary>
public record ActivityZone
{
    /// <summary>The zone score reported for the activity.</summary>
    [JsonPropertyName("score")] public int Score { get; init; }
    /// <summary>The distribution buckets of the zone.</summary>
    [JsonPropertyName("distribution_buckets")] public IList<TimeBucket> DistributionBuckets { get; init; } = new List<TimeBucket>();
    /// <summary>The type of zone, such as <c>heartrate</c> or <c>power</c>.</summary>
    [JsonPropertyName("type")] public string Type { get; init; } = string.Empty;
    /// <summary>Whether the zone data is based on sensor measurements.</summary>
    [JsonPropertyName("sensor_based")] public bool SensorBased { get; init; }
    /// <summary>The points total reported for the zone.</summary>
    [JsonPropertyName("points")] public int Points { get; init; }
    /// <summary>Whether the athlete has configured custom zones.</summary>
    [JsonPropertyName("custom_zones")] public bool CustomZones { get; init; }
    /// <summary>The upper bound of the zone.</summary>
    [JsonPropertyName("max")] public int Max { get; init; }
}

/// <summary>
/// Represents a single bucket of time spent within a zone range.
/// </summary>
public record TimeBucket
{
    /// <summary>The lower bound of the bucket.</summary>
    [JsonPropertyName("min")] public int Min { get; init; }
    /// <summary>The upper bound of the bucket.</summary>
    [JsonPropertyName("max")] public int Max { get; init; }
    /// <summary>The time spent in the bucket, in seconds.</summary>
    [JsonPropertyName("time")] public int Time { get; init; }
}
