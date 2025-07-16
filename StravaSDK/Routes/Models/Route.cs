using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;
using StravaSDK.Segments.Models;

namespace StravaSDK.Routes.Models;

/// <summary>
/// Represents a route created by an athlete.
/// </summary>
public record Route
{
    /// <summary>
    /// The athlete who created the route.
    /// </summary>
    [JsonPropertyName("athlete")] public SummaryAthlete Athlete { get; init; } = new();
    
    /// <summary>
    /// The description of the route.
    /// </summary>
    [JsonPropertyName("description")] public string Description { get; init; } = string.Empty;
    
    /// <summary>
    /// The route's distance in meters.
    /// </summary>
    [JsonPropertyName("distance")] public float Distance { get; init; }
    
    /// <summary>
    /// The route's elevation gain in meters.
    /// </summary>
    [JsonPropertyName("elevation_gain")] public float ElevationGain { get; init; }
    
    /// <summary>
    /// The route's unique identifier.
    /// </summary>
    [JsonPropertyName("id")] public long Id { get; init; }
    
    /// <summary>
    /// The route's identifier as a string.
    /// </summary>
    [JsonPropertyName("id_str")] public string IdStr { get; init; } = string.Empty;
    
    /// <summary>
    /// The route's polyline map.
    /// </summary>
    [JsonPropertyName("map")] public PolylineMap Map { get; init; } = new();
    
    /// <summary>
    /// The route's name.
    /// </summary>
    [JsonPropertyName("name")] public string Name { get; init; } = string.Empty;
    
    /// <summary>
    /// Whether the route is private.
    /// </summary>
    [JsonPropertyName("private")] public bool Private { get; init; }
    
    /// <summary>
    /// Whether the route is starred by the authenticated athlete.
    /// </summary>
    [JsonPropertyName("starred")] public bool Starred { get; init; }
    
    /// <summary>
    /// The route's timestamp.
    /// </summary>
    [JsonPropertyName("timestamp")] public int Timestamp { get; init; }
    
    /// <summary>
    /// The route's type. 1 for ride, 2 for run.
    /// </summary>
    [JsonPropertyName("type")] public int Type { get; init; }
    
    /// <summary>
    /// The route's sub-type. 1 for road, 2 for mountain bike, 3 for cyclocross, 4 for trail, 5 for mixed.
    /// </summary>
    [JsonPropertyName("sub_type")] public int SubType { get; init; }
    
    /// <summary>
    /// The time at which the route was created.
    /// </summary>
    [JsonPropertyName("created_at")] public DateTime CreatedAt { get; init; }
    
    /// <summary>
    /// The time at which the route was last updated.
    /// </summary>
    [JsonPropertyName("updated_at")] public DateTime UpdatedAt { get; init; }
    
    /// <summary>
    /// The route's estimated moving time in seconds.
    /// </summary>
    [JsonPropertyName("estimated_moving_time")] public int EstimatedMovingTime { get; init; }
    
    /// <summary>
    /// The segments that this route includes.
    /// </summary>
    [JsonPropertyName("segments")] public SummarySegment[] Segments { get; init; } = [];
    
    /// <summary>
    /// The waypoints for this route.
    /// </summary>
    [JsonPropertyName("waypoints")] public Waypoint[] Waypoints { get; init; } = [];
}