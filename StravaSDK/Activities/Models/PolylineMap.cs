using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

public record PolylineMap
{
    [JsonPropertyName("id")] public string? Id { get; init; }
    [JsonPropertyName("polyline")] public string? Polyline { get; init; }
    [JsonPropertyName("summary_polyline")] public string? SummaryPolyline { get; init; }
}