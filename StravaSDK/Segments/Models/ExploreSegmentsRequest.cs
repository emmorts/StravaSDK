using System.Text.Json.Serialization;
using StravaSDK.Common;

namespace StravaSDK.Segments.Models;

/// <summary>
/// Request parameters for exploring top Strava segments within a geographic bounding box.
/// </summary>
public record ExploreSegmentsRequest
{
    /// <summary>
    /// The southwest corner of the search bounding box.
    /// </summary>
    public required Coordinates SouthWest { get; init; }

    /// <summary>
    /// The northeast corner of the search bounding box.
    /// </summary>
    public required Coordinates NorthEast { get; init; }

    /// <summary>
    /// The desired activity type, either <c>running</c> or <c>riding</c>.
    /// </summary>
    public string? ActivityType { get; init; }

    /// <summary>
    /// The minimum climb category to include, from 0 to 5. 0 = uncategorized, 1 = Category 4, 2 = Category 3, 3 = Category 2, 4 = Category 1, 5 = Hors Catégorie.
    /// </summary>
    public int? MinCat { get; init; }

    /// <summary>
    /// The maximum climb category to include, from 0 to 5. 0 = uncategorized, 1 = Category 4, 2 = Category 3, 3 = Category 2, 4 = Category 1, 5 = Hors Catégorie.
    /// </summary>
    public int? MaxCat { get; init; }
}

/// <summary>
/// Response model for exploring segments.
/// </summary>
public record ExploreSegmentsResponse
{
    /// <summary>
    /// The segments found by the exploration.
    /// </summary>
    [JsonPropertyName("segments")]
    public IList<ExploreSegment> Segments { get; init; } = [];
}

/// <summary>
/// Represents a segment found by segment exploration.
/// </summary>
public record ExploreSegment
{
    /// <summary>
    /// The unique identifier of the segment.
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; init; }

    /// <summary>
    /// The name of the segment.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// The segment's climb category, from 0 (uncategorized) to 5 (Hors Catégorie).
    /// </summary>
    [JsonPropertyName("climb_category")]
    public int ClimbCategory { get; init; }

    /// <summary>
    /// The textual description of the segment's climb category as returned by Strava.
    /// </summary>
    [JsonPropertyName("climb_category_desc")]
    public string ClimbCategoryDesc { get; init; } = string.Empty;

    /// <summary>
    /// The segment's average grade in percent.
    /// </summary>
    [JsonPropertyName("avg_grade")]
    public decimal AvgGrade { get; init; }

    /// <summary>
    /// The segment's starting point as [latitude, longitude] in decimal degrees.
    /// </summary>
    [JsonPropertyName("start_latlng")]
    public decimal[] StartLatLng { get; init; } = [];

    /// <summary>
    /// The segment's ending point as [latitude, longitude] in decimal degrees.
    /// </summary>
    [JsonPropertyName("end_latlng")]
    public decimal[] EndLatLng { get; init; } = [];

    /// <summary>
    /// The difference in elevation between the segment's start and end in meters.
    /// </summary>
    [JsonPropertyName("elev_difference")]
    public decimal ElevDifference { get; init; }

    /// <summary>
    /// The segment's distance in meters.
    /// </summary>
    [JsonPropertyName("distance")]
    public decimal Distance { get; init; }

    /// <summary>
    /// The segment's encoded polyline.
    /// </summary>
    [JsonPropertyName("points")]
    public string Points { get; init; } = string.Empty;

    /// <summary>
    /// Whether the authenticated athlete has starred the segment.
    /// </summary>
    [JsonPropertyName("starred")]
    public bool Starred { get; init; }
}
