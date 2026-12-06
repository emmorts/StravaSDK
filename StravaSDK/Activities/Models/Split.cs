using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

public record Split
{
    [JsonPropertyName("average_speed")] public decimal AverageSpeed { get; init; }
    [JsonPropertyName("distance")] public decimal Distance { get; init; }
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }
    [JsonPropertyName("elevation_difference")] public decimal? ElevationDifference { get; init; }
    [JsonPropertyName("moving_time")] public int MovingTime { get; init; }
    [JsonPropertyName("pace_zone")] public int PaceZone { get; init; }
    [JsonPropertyName("split")] public int SplitNumber { get; init; }
}
