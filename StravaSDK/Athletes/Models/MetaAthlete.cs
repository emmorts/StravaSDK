using System.Text.Json.Serialization;

namespace StravaSDK.Athletes.Models;

/// <summary>
/// Represents a meta athlete with minimal information.
/// </summary>
public record MetaAthlete
{
    /// <summary>
    /// The unique identifier of the athlete.
    /// </summary>
    [JsonPropertyName("id")] public long Id { get; init; }

    /// <summary>
    /// String representation of the athlete identifier, recommended for consumers that cannot safely represent 64-bit integers.
    /// </summary>
    [JsonPropertyName("id_str")] public string IdStr { get; init; } = string.Empty;

    /// <summary>
    /// The resource state of the athlete.
    /// </summary>
    [JsonPropertyName("resource_state")] public int ResourceState { get; init; }
}
