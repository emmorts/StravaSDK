using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents the activity stats of an athlete.
/// </summary>
public record ActivityStats
{
    /// <summary>The athlete's longest ride, in meters.</summary>
    [JsonPropertyName("biggest_ride_distance")] public decimal? BiggestRideDistance { get; init; }
    /// <summary>The athlete's highest climb, in meters.</summary>
    [JsonPropertyName("biggest_climb_elevation_gain")] public decimal? BiggestClimbElevationGain { get; init; }
    [JsonPropertyName("recent_ride_totals")] public ActivityTotal RecentRideTotals { get; init; } = new();
    [JsonPropertyName("recent_run_totals")] public ActivityTotal RecentRunTotals { get; init; } = new();
    [JsonPropertyName("recent_swim_totals")] public ActivityTotal RecentSwimTotals { get; init; } = new();
    [JsonPropertyName("ytd_ride_totals")] public ActivityTotal YtdRideTotals { get; init; } = new();
    [JsonPropertyName("ytd_run_totals")] public ActivityTotal YtdRunTotals { get; init; } = new();
    [JsonPropertyName("ytd_swim_totals")] public ActivityTotal YtdSwimTotals { get; init; } = new();
    [JsonPropertyName("all_ride_totals")] public ActivityTotal AllRideTotals { get; init; } = new();
    [JsonPropertyName("all_run_totals")] public ActivityTotal AllRunTotals { get; init; } = new();
    [JsonPropertyName("all_swim_totals")] public ActivityTotal AllSwimTotals { get; init; } = new();
}
