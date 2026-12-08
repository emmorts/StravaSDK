using System.Text.Json.Serialization;
using StravaSDK.Athletes;
using StravaSDK.Athletes.Models;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents a lap of an activity.
/// </summary>
public record Lap
{
    /// <summary>The unique identifier of the lap.</summary>
    [JsonPropertyName("id")] public long Id { get; init; }
    /// <summary>The activity the lap belongs to.</summary>
    [JsonPropertyName("activity")] public MetaActivity? Activity { get; init; }
    /// <summary>The athlete who performed the lap.</summary>
    [JsonPropertyName("athlete")] public MetaAthlete? Athlete { get; init; }
    /// <summary>The average cadence of the lap, in revolutions per minute.</summary>
    [JsonPropertyName("average_cadence")] public decimal AverageCadence { get; init; }
    /// <summary>The average speed of the lap, in metres per second.</summary>
    [JsonPropertyName("average_speed")] public decimal AverageSpeed { get; init; }
    /// <summary>The distance of the lap, in metres.</summary>
    [JsonPropertyName("distance")] public decimal Distance { get; init; }
    /// <summary>The elapsed time of the lap, in seconds.</summary>
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }
    /// <summary>The index of the lap's first data point within the activity streams.</summary>
    [JsonPropertyName("start_index")] public int StartIndex { get; init; }
    /// <summary>The index of the lap's last data point within the activity streams.</summary>
    [JsonPropertyName("end_index")] public int EndIndex { get; init; }
    /// <summary>The index of the lap within the activity.</summary>
    [JsonPropertyName("lap_index")] public int LapIndex { get; init; }
    /// <summary>The maximum speed of the lap, in metres per second.</summary>
    [JsonPropertyName("max_speed")] public decimal MaxSpeed { get; init; }
    /// <summary>The moving time of the lap, in seconds.</summary>
    [JsonPropertyName("moving_time")] public int MovingTime { get; init; }
    /// <summary>The name of the lap.</summary>
    [JsonPropertyName("name")] public string? Name { get; init; }
    /// <summary>The pace zone of the lap.</summary>
    [JsonPropertyName("pace_zone")] public int PaceZone { get; init; }
    /// <summary>The split index of the lap.</summary>
    [JsonPropertyName("split")] public int Split { get; init; }
    /// <summary>The start time of the lap in UTC.</summary>
    [JsonPropertyName("start_date")] public DateTime StartDate { get; init; }
    /// <summary>The start time of the lap in the activity's local time zone.</summary>
    [JsonPropertyName("start_date_local")] public DateTime StartDateLocal { get; init; }
    /// <summary>The total elevation gain of the lap, in metres.</summary>
    [JsonPropertyName("total_elevation_gain")] public decimal TotalElevationGain { get; init; }
}
