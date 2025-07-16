using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;

namespace StravaSDK.Segments.Models;

/// <summary>
/// Represents a detailed segment with additional information beyond the summary.
/// </summary>
public record DetailedSegment : SummarySegment
{
    /// <summary>
    /// The time at which the segment was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// The time at which the segment was last updated.
    /// </summary>
    [JsonPropertyName("updated_at")]
    public DateTime UpdatedAt { get; init; }

    /// <summary>
    /// Total elevation gain in meters.
    /// </summary>
    [JsonPropertyName("total_elevation_gain")]
    public decimal TotalElevationGain { get; init; }

    /// <summary>
    /// The segment's star count.
    /// </summary>
    [JsonPropertyName("star_count")]
    public int StarCount { get; init; }

    /// <summary>
    /// Whether the authenticated athlete has starred this segment.
    /// </summary>
    [JsonPropertyName("starred")]
    public bool Starred { get; init; }

    /// <summary>
    /// The segment's effort count.
    /// </summary>
    [JsonPropertyName("effort_count")]
    public int EffortCount { get; init; }

    /// <summary>
    /// The segment's athlete count.
    /// </summary>
    [JsonPropertyName("athlete_count")]
    public int AthleteCount { get; init; }

    /// <summary>
    /// Whether the segment is hazardous.
    /// </summary>
    [JsonPropertyName("hazardous")]
    public bool Hazardous { get; init; }

    /// <summary>
    /// The segment's map.
    /// </summary>
    [JsonPropertyName("map")]
    public PolylineMap Map { get; init; } = new();
}