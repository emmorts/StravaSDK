using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents a split of an activity, such as a kilometre or mile.
/// </summary>
public record Split
{
    /// <summary>The average speed of the split, in metres per second.</summary>
    [JsonPropertyName("average_speed")] public decimal AverageSpeed { get; init; }
    /// <summary>The distance of the split, in metres.</summary>
    [JsonPropertyName("distance")] public decimal Distance { get; init; }
    /// <summary>The elapsed time of the split, in seconds.</summary>
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }
    /// <summary>The elevation difference of the split, in metres.</summary>
    [JsonPropertyName("elevation_difference")] public decimal? ElevationDifference { get; init; }
    /// <summary>The moving time of the split, in seconds.</summary>
    [JsonPropertyName("moving_time")] public int MovingTime { get; init; }
    /// <summary>The pace zone of the split.</summary>
    [JsonPropertyName("pace_zone")] public int PaceZone { get; init; }
    /// <summary>The index of the split within the activity.</summary>
    [JsonPropertyName("split")] public int SplitNumber { get; init; }
}
