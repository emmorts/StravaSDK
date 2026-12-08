using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents aggregated activity totals for a period or sport.
/// </summary>
public record ActivityTotal
{
    /// <summary>The number of activities included in the totals.</summary>
    [JsonPropertyName("count")] public int Count { get; init; }
    /// <summary>The total distance, in metres.</summary>
    [JsonPropertyName("distance")] public decimal Distance { get; init; }
    /// <summary>The total moving time, in seconds.</summary>
    [JsonPropertyName("moving_time")] public int MovingTime { get; init; }
    /// <summary>The total elapsed time, in seconds.</summary>
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }
    /// <summary>The total elevation gain, in metres.</summary>
    [JsonPropertyName("elevation_gain")] public decimal ElevationGain { get; init; }
    /// <summary>The total number of achievements in the included activities.</summary>
    [JsonPropertyName("achievement_count")] public int AchievementCount { get; init; }
}
