using System.Text.Json.Serialization;

namespace StravaSDK.Segments.Models;

public record SummarySegment
{
    [JsonPropertyName("id")] public long Id { get; init; }
    [JsonPropertyName("name")] public string Name { get; init; }
    [JsonPropertyName("activity_type")] public string ActivityType { get; init; }
    [JsonPropertyName("distance")] public decimal Distance { get; init; }
    [JsonPropertyName("average_grade")] public decimal AverageGrade { get; init; }
    [JsonPropertyName("maximum_grade")] public decimal MaximumGrade { get; init; }
    [JsonPropertyName("elevation_high")] public decimal ElevationHigh { get; init; }
    [JsonPropertyName("elevation_low")] public decimal ElevationLow { get; init; }
    [JsonPropertyName("start_latlng")] public decimal[] StartLatLng { get; init; }
    [JsonPropertyName("end_latlng")] public decimal[] EndLatLng { get; init; }
    [JsonPropertyName("climb_category")] public int ClimbCategory { get; init; }
    [JsonPropertyName("city")] public string City { get; init; }
    [JsonPropertyName("state")] public string State { get; init; }
    [JsonPropertyName("country")] public string Country { get; init; }
    [JsonPropertyName("private")] public bool Private { get; init; }
    [JsonPropertyName("athlete_pr_effort")] public SummarySegmentEffort AthletePrEffort { get; init; }
    [JsonPropertyName("athlete_segment_stats")] public SummaryPRSegmentEffort AthleteSegmentStats { get; init; }
}