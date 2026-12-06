using System.Text.Json.Serialization;

namespace StravaSDK.Routes.Models;

/// <summary>
/// Represents a waypoint on a route.
/// </summary>
public record Waypoint
{
    /// <summary>
    /// The location along the route that the waypoint is closest to.
    /// </summary>
    [JsonPropertyName("latlng")] public decimal[] LatLng { get; init; } = [];

    /// <summary>
    /// A location off of the route that the waypoint is, when present.
    /// </summary>
    [JsonPropertyName("target_latlng")] public decimal[] TargetLatLng { get; init; } = [];

    /// <summary>
    /// Categories that the waypoint belongs to.
    /// </summary>
    [JsonPropertyName("categories")] public string[] Categories { get; init; } = [];

    /// <summary>
    /// The number of meters along the route at which the waypoint is located.
    /// </summary>
    [JsonPropertyName("distance_into_route")] public float DistanceIntoRoute { get; init; }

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
