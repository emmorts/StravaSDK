using System.Text.Json.Serialization;

namespace StravaSDK.Segments.Models;

public record SummarySegment
{
    [JsonPropertyName("id")] public long Id { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;
    [JsonPropertyName("activity_type")] public string ActivityType { get; init; } = string.Empty;
    [JsonPropertyName("distance")] public decimal Distance { get; init; }
    [JsonPropertyName("average_grade")] public decimal AverageGrade { get; init; }
    [JsonPropertyName("maximum_grade")] public decimal MaximumGrade { get; init; }
    [JsonPropertyName("elevation_high")] public decimal ElevationHigh { get; init; }
    [JsonPropertyName("elevation_low")] public decimal ElevationLow { get; init; }
    [JsonPropertyName("start_latlng")] public decimal[] StartLatLng { get; init; } = [];
    [JsonPropertyName("end_latlng")] public decimal[] EndLatLng { get; init; } = [];
    [JsonPropertyName("climb_category")] public int ClimbCategory { get; init; }
    [JsonPropertyName("city")] public string City { get; init; } = string.Empty;
    [JsonPropertyName("state")] public string State { get; init; } = string.Empty;
    [JsonPropertyName("country")] public string Country { get; init; } = string.Empty;
    [JsonPropertyName("private")] public bool Private { get; init; }
    [JsonPropertyName("athlete_pr_effort")] public SummarySegmentEffort AthletePrEffort { get; init; } = new();
    [JsonPropertyName("athlete_segment_stats")] public SummaryPRSegmentEffort AthleteSegmentStats { get; init; } = new();
}