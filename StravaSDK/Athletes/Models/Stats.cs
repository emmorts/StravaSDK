using System.Text.Json.Serialization;

namespace StravaSDK.Athletes.Models;

/// <summary>
/// Represents the activity stats of an athlete.
/// </summary>
public record Stats
{
    /// <summary>
    /// The athlete's biggest ride distance.
    /// </summary>
    [JsonPropertyName("biggest_ride_distance")]
    public decimal? BiggestRideDistance { get; init; }

    /// <summary>
    /// The athlete's biggest climb elevation gain.
    /// </summary>
    [JsonPropertyName("biggest_climb_elevation_gain")]
    public decimal? BiggestClimbElevationGain { get; init; }

    /// <summary>
    /// The athlete's recent ride totals.
    /// </summary>
    [JsonPropertyName("recent_ride_totals")]
    public ActivityTotals RecentRideTotals { get; init; } = new();

    /// <summary>
    /// The athlete's recent run totals.
    /// </summary>
    [JsonPropertyName("recent_run_totals")]
    public ActivityTotals RecentRunTotals { get; init; } = new();

    /// <summary>
    /// The athlete's recent swim totals.
    /// </summary>
    [JsonPropertyName("recent_swim_totals")]
    public ActivityTotals RecentSwimTotals { get; init; } = new();

    /// <summary>
    /// The athlete's year-to-date ride totals.
    /// </summary>
    [JsonPropertyName("ytd_ride_totals")]
    public ActivityTotals YtdRideTotals { get; init; } = new();

    /// <summary>
    /// The athlete's year-to-date run totals.
    /// </summary>
    [JsonPropertyName("ytd_run_totals")]
    public ActivityTotals YtdRunTotals { get; init; } = new();

    /// <summary>
    /// The athlete's year-to-date swim totals.
    /// </summary>
    [JsonPropertyName("ytd_swim_totals")]
    public ActivityTotals YtdSwimTotals { get; init; } = new();

    /// <summary>
    /// The athlete's all-time ride totals.
    /// </summary>
    [JsonPropertyName("all_ride_totals")]
    public ActivityTotals AllRideTotals { get; init; } = new();

    /// <summary>
    /// The athlete's all-time run totals.
    /// </summary>
    [JsonPropertyName("all_run_totals")]
    public ActivityTotals AllRunTotals { get; init; } = new();

    /// <summary>
    /// The athlete's all-time swim totals.
    /// </summary>
    [JsonPropertyName("all_swim_totals")]
    public ActivityTotals AllSwimTotals { get; init; } = new();
}

/// <summary>
/// Represents activity totals for a specific time period.
/// </summary>
public record ActivityTotals
{
    /// <summary>
    /// The total number of activities.
    /// </summary>
    [JsonPropertyName("count")]
    public int Count { get; init; }

    /// <summary>
    /// The total distance in meters.
    /// </summary>
    [JsonPropertyName("distance")]
    public decimal Distance { get; init; }

    /// <summary>
    /// The total moving time in seconds.
    /// </summary>
    [JsonPropertyName("moving_time")]
    public int MovingTime { get; init; }

    /// <summary>
    /// The total elapsed time in seconds.
    /// </summary>
    [JsonPropertyName("elapsed_time")]
    public int ElapsedTime { get; init; }

    /// <summary>
    /// The total elevation gain in meters.
    /// </summary>
    [JsonPropertyName("elevation_gain")]
    public decimal ElevationGain { get; init; }

    /// <summary>
    /// The total achievement count.
    /// </summary>
    [JsonPropertyName("achievement_count")]
    public int AchievementCount { get; init; }
}