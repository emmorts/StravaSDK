using System.Text.Json.Serialization;
using StravaSDK.Common;

namespace StravaSDK.Gear.Models;

/// <summary>
/// Summary representation of a piece of gear.
/// </summary>
public record SummaryGear
{
    /// <summary>
    /// The gear's unique identifier.
    /// </summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>
    /// Whether this is the athlete's primary gear of its type.
    /// </summary>
    [JsonPropertyName("primary")] public bool Primary { get; init; }

    /// <summary>
    /// The gear's name.
    /// </summary>
    [JsonPropertyName("name")] public string? Name { get; init; }

    /// <summary>
    /// The distance logged on the gear, in meters.
    /// </summary>
    [JsonPropertyName("distance")] public decimal Distance { get; init; }

    /// <summary>
    /// The resource state of the gear.
    /// </summary>
    [JsonPropertyName("resource_state")] public ResourceState ResourceState { get; init; }
}