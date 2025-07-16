using System.Text.Json.Serialization;

namespace StravaSDK.Routes.Models;

/// <summary>
/// Represents a waypoint on a route.
/// </summary>
public record Waypoint
{
    /// <summary>
    /// The waypoint's latitude and longitude coordinates.
    /// </summary>
    [JsonPropertyName("latlng")] public decimal[] LatLng { get; init; } = [];
    
    /// <summary>
    /// The waypoint's title or name.
    /// </summary>
    [JsonPropertyName("title")] public string Title { get; init; } = string.Empty;
    
    /// <summary>
    /// The waypoint's description.
    /// </summary>
    [JsonPropertyName("description")] public string Description { get; init; } = string.Empty;
    
    /// <summary>
    /// The waypoint's category or type.
    /// </summary>
    [JsonPropertyName("category")] public string Category { get; init; } = string.Empty;
}