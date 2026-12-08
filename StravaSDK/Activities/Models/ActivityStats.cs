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
    /// <summary>Totals for the athlete's recent rides.</summary>
    [JsonPropertyName("recent_ride_totals")] public ActivityTotal RecentRideTotals { get; init; } = new();
    /// <summary>Totals for the athlete's recent runs.</summary>
    [JsonPropertyName("recent_run_totals")] public ActivityTotal RecentRunTotals { get; init; } = new();
    /// <summary>Totals for the athlete's recent swims.</summary>
    [JsonPropertyName("recent_swim_totals")] public ActivityTotal RecentSwimTotals { get; init; } = new();
    /// <summary>Year-to-date totals for the athlete's rides.</summary>
    [JsonPropertyName("ytd_ride_totals")] public ActivityTotal YtdRideTotals { get; init; } = new();
    /// <summary>Year-to-date totals for the athlete's runs.</summary>
    [JsonPropertyName("ytd_run_totals")] public ActivityTotal YtdRunTotals { get; init; } = new();
    /// <summary>Year-to-date totals for the athlete's swims.</summary>
    [JsonPropertyName("ytd_swim_totals")] public ActivityTotal YtdSwimTotals { get; init; } = new();
    /// <summary>All-time totals for the athlete's rides.</summary>
    [JsonPropertyName("all_ride_totals")] public ActivityTotal AllRideTotals { get; init; } = new();
    /// <summary>All-time totals for the athlete's runs.</summary>
    [JsonPropertyName("all_run_totals")] public ActivityTotal AllRunTotals { get; init; } = new();
    /// <summary>All-time totals for the athlete's swims.</summary>
    [JsonPropertyName("all_swim_totals")] public ActivityTotal AllSwimTotals { get; init; } = new();
}
