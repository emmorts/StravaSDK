using System.Text.Json.Serialization;
using StravaSDK.Athletes;
using StravaSDK.Athletes.Models;

namespace StravaSDK.Activities.Models;

public record Lap
{
    [JsonPropertyName("id")] public long Id { get; init; }
    [JsonPropertyName("activity")] public MetaActivity? Activity { get; init; }
    [JsonPropertyName("athlete")] public MetaAthlete? Athlete { get; init; }
    [JsonPropertyName("average_cadence")] public decimal AverageCadence { get; init; }
    [JsonPropertyName("average_speed")] public decimal AverageSpeed { get; init; }
    [JsonPropertyName("distance")] public decimal Distance { get; init; }
    [JsonPropertyName("elapsed_time")] public int ElapsedTime { get; init; }
    [JsonPropertyName("start_index")] public int StartIndex { get; init; }
    [JsonPropertyName("end_index")] public int EndIndex { get; init; }
    [JsonPropertyName("lap_index")] public int LapIndex { get; init; }
    [JsonPropertyName("max_speed")] public decimal MaxSpeed { get; init; }
    [JsonPropertyName("moving_time")] public int MovingTime { get; init; }
    [JsonPropertyName("name")] public string? Name { get; init; }
    [JsonPropertyName("pace_zone")] public int PaceZone { get; init; }
    [JsonPropertyName("split")] public int Split { get; init; }
    [JsonPropertyName("start_date")] public DateTime StartDate { get; init; }
    [JsonPropertyName("start_date_local")] public DateTime StartDateLocal { get; init; }
    [JsonPropertyName("total_elevation_gain")] public decimal TotalElevationGain { get; init; }
}