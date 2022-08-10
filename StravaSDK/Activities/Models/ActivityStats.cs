using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

public record ActivityStats
{
    [JsonPropertyName("biggest_ride_distance")] public double? BiggestRideDistance { get; init; }
    [JsonPropertyName("biggest_climb_elevation_gain")] public double? BiggestClimbElevationGain { get; init; }
    [JsonPropertyName("recent_ride_totals")] public ActivityTotal RecentRideTotals { get; init; }
    [JsonPropertyName("recent_run_totals")] public ActivityTotal RecentRunTotals { get; init; }
    [JsonPropertyName("recent_swim_totals")] public ActivityTotal RecentSwimTotals { get; init; }
    [JsonPropertyName("ytd_ride_totals")] public ActivityTotal YtdRideTotals { get; init; }
    [JsonPropertyName("ytd_run_totals")] public ActivityTotal YtdRunTotals { get; init; }
    [JsonPropertyName("ytd_swim_totals")] public ActivityTotal YtdSwimTotals { get; init; }
    [JsonPropertyName("all_ride_totals")] public ActivityTotal AllRideTotals { get; init; }
    [JsonPropertyName("all_run_totals")] public ActivityTotal AllRunTotals { get; init; }
    [JsonPropertyName("all_swim_totals")] public ActivityTotal AllSwimTotals { get; init; }
}