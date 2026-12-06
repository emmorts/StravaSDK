using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

public record ActivityTotal
{
    [JsonPropertyName("count")] public int Count { get; init; }
    [JsonPropertyName("distance")] public decimal Distance { get; init; }
    [JsonPropertyName("moving_time")] public int MovingTime { get; init; }
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }
    [JsonPropertyName("elevation_gain")] public decimal ElevationGain { get; init; }
    [JsonPropertyName("achievement_count")] public int AchievementCount { get; init; }
}