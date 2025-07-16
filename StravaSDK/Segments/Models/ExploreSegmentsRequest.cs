using System.Text.Json.Serialization;

namespace StravaSDK.Segments.Models;

/// <summary>
/// Request model for exploring segments.
/// </summary>
public record ExploreSegmentsRequest
{
    /// <summary>
    /// The latitude and longitude representing a point within the area to explore.
    /// </summary>
    [JsonPropertyName("bounds")]
    public required string Bounds { get; init; }

    /// <summary>
    /// Desired activity type. May be "running" or "riding".
    /// </summary>
    [JsonPropertyName("activity_type")]
    public string? ActivityType { get; init; }

    /// <summary>
    /// The minimum and maximum distance for the search.
    /// </summary>
    [JsonPropertyName("min_cat")]
    public int? MinCat { get; init; }

    /// <summary>
    /// The maximum category for the search.
    /// </summary>
    [JsonPropertyName("max_cat")]
    public int? MaxCat { get; init; }
}

/// <summary>
/// Response model for exploring segments.
/// </summary>
public record ExploreSegmentsResponse
{
    /// <summary>
    /// The segments found in the exploration.
    /// </summary>
    [JsonPropertyName("segments")]
    public IList<ExploreSegment> Segments { get; init; } = [];
}

/// <summary>
/// Represents a segment found during exploration.
/// </summary>
public record ExploreSegment
{
    /// <summary>
    /// The segment's unique identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; init; }

    /// <summary>
    /// The name of the segment.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// The segment's climb category.
    /// </summary>
    [JsonPropertyName("climb_category")]
    public int ClimbCategory { get; init; }

    /// <summary>
    /// The segment's climb category description.
    /// </summary>
    [JsonPropertyName("climb_category_desc")]
    public string ClimbCategoryDesc { get; init; } = string.Empty;

    /// <summary>
    /// The segment's average grade.
    /// </summary>
    [JsonPropertyName("avg_grade")]
    public decimal AvgGrade { get; init; }

    /// <summary>
    /// The segment's starting latitude and longitude.
    /// </summary>
    [JsonPropertyName("start_latlng")]
    public decimal[] StartLatLng { get; init; } = [];

    /// <summary>
    /// The segment's ending latitude and longitude.
    /// </summary>
    [JsonPropertyName("end_latlng")]
    public decimal[] EndLatLng { get; init; } = [];

    /// <summary>
    /// The segment's elevation difference.
    /// </summary>
    [JsonPropertyName("elev_difference")]
    public decimal ElevDifference { get; init; }

    /// <summary>
    /// The segment's distance.
    /// </summary>
    [JsonPropertyName("distance")]
    public decimal Distance { get; init; }

    /// <summary>
    /// The segment's points.
    /// </summary>
    [JsonPropertyName("points")]
    public string Points { get; init; } = string.Empty;

    /// <summary>
    /// Whether the segment is starred by the authenticated athlete.
    /// </summary>
    [JsonPropertyName("starred")]
    public bool Starred { get; init; }
}