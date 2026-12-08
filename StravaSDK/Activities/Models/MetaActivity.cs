using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents the minimal identifier information for an activity.
/// </summary>
public record MetaActivity
{
    /// <summary>The unique identifier of the activity.</summary>
    [JsonPropertyName("id")] public long Id { get; init; }
    /// <summary>String representation of the identifier, recommended for consumers that cannot safely represent 64-bit integers.</summary>
    [JsonPropertyName("id_str")] public string IdStr { get; init; } = string.Empty;
}
