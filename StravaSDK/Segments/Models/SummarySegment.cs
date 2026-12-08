using System.Text.Json.Serialization;

namespace StravaSDK.Segments.Models;

/// <summary>
/// Represents a segment summary, as returned in lists and as the segment reference on an activity effort.
/// </summary>
public record SummarySegment
{
    /// <summary>
    /// The unique identifier of the segment.
    /// </summary>
    [JsonPropertyName("id")] public long Id { get; init; }

    /// <summary>
    /// The name of the segment.
    /// </summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;

    /// <summary>
    /// The activity type the segment is associated with, as returned by Strava.
    /// </summary>
    [JsonPropertyName("activity_type")] public string ActivityType { get; init; } = string.Empty;

    /// <summary>
    /// The segment's distance in meters.
    /// </summary>
    [JsonPropertyName("distance")] public decimal Distance { get; init; }

    /// <summary>
    /// The segment's average grade in percent.
    /// </summary>
    [JsonPropertyName("average_grade")] public decimal AverageGrade { get; init; }

    /// <summary>
    /// The segment's maximum grade in percent.
    /// </summary>
    [JsonPropertyName("maximum_grade")] public decimal MaximumGrade { get; init; }

    /// <summary>
    /// The highest elevation on the segment in meters.
    /// </summary>
    [JsonPropertyName("elevation_high")] public decimal ElevationHigh { get; init; }

    /// <summary>
    /// The lowest elevation on the segment in meters.
    /// </summary>
    [JsonPropertyName("elevation_low")] public decimal ElevationLow { get; init; }

    /// <summary>
    /// The segment's starting point as [latitude, longitude] in decimal degrees.
    /// </summary>
    [JsonPropertyName("start_latlng")] public decimal[] StartLatLng { get; init; } = [];

    /// <summary>
    /// The segment's ending point as [latitude, longitude] in decimal degrees.
    /// </summary>
    [JsonPropertyName("end_latlng")] public decimal[] EndLatLng { get; init; } = [];

    /// <summary>
    /// The segment's climb category, from 0 (uncategorized) to 5 (Hors Catégorie).
    /// </summary>
    [JsonPropertyName("climb_category")] public int ClimbCategory { get; init; }

    /// <summary>
    /// The city in which the segment is located.
    /// </summary>
    [JsonPropertyName("city")] public string City { get; init; } = string.Empty;

    /// <summary>
    /// The state or region in which the segment is located.
    /// </summary>
    [JsonPropertyName("state")] public string State { get; init; } = string.Empty;

    /// <summary>
    /// The country in which the segment is located.
    /// </summary>
    [JsonPropertyName("country")] public string Country { get; init; } = string.Empty;

    /// <summary>
    /// Whether the segment is private.
    /// </summary>
    [JsonPropertyName("private")] public bool Private { get; init; }

    /// <summary>
    /// The authenticated athlete's personal record effort on the segment.
    /// </summary>
    [JsonPropertyName("athlete_pr_effort")] public SummaryPRSegmentEffort AthletePrEffort { get; init; } = new();

    /// <summary>
    /// The authenticated athlete's statistics on the segment.
    /// </summary>
    [JsonPropertyName("athlete_segment_stats")] public SummarySegmentEffort AthleteSegmentStats { get; init; } = new();
}
