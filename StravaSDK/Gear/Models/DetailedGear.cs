using System.Text.Json.Serialization;
using StravaSDK.Common;

namespace StravaSDK.Gear.Models;

/// <summary>
/// Represents detailed gear information.
/// </summary>
public record DetailedGear
{
    /// <summary>
    /// The gear's unique identifier.
    /// </summary>
    [JsonPropertyName("id")] public string? Id { get; init; }

    /// <summary>
    /// The resource state of the gear.
    /// </summary>
    [JsonPropertyName("resource_state")] public ResourceState ResourceState { get; init; }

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
    /// The gear's brand name.
    /// </summary>
    [JsonPropertyName("brand_name")] public string? BrandName { get; init; }

    /// <summary>
    /// The gear's model name.
    /// </summary>
    [JsonPropertyName("model_name")] public string? ModelName { get; init; }

    /// <summary>
    /// The gear's frame type.
    /// </summary>
    [JsonPropertyName("frame_type")] public int? FrameType { get; init; }

    /// <summary>
    /// The athlete's description of the gear.
    /// </summary>
    [JsonPropertyName("description")] public string? Description { get; init; }
}
