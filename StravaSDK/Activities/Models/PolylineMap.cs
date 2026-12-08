using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents the map of an activity or segment as encoded polylines.
/// </summary>
public record PolylineMap
{
    /// <summary>The unique identifier of the map.</summary>
    [JsonPropertyName("id")] public string? Id { get; init; }
    /// <summary>The encoded polyline of the full map.</summary>
    [JsonPropertyName("polyline")] public string? Polyline { get; init; }
    /// <summary>The encoded polyline of the map summary.</summary>
    [JsonPropertyName("summary_polyline")] public string? SummaryPolyline { get; init; }
}
