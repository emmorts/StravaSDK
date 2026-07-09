using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents summary information about photos associated with an activity.
/// </summary>
public record PhotosSummary
{
    /// <summary>
    /// Gets the total count of photos.
    /// </summary>
    [JsonPropertyName("count")] public int Count { get; init; }
    
    /// <summary>
    /// Gets the primary photo information.
    /// </summary>
    [JsonPropertyName("primary")] public PhotosSummaryPrimary? Primary { get; init; }
    
    /// <summary>
    /// Gets whether to use the primary photo.
    /// </summary>
    [JsonPropertyName("use_primary_photo")] public bool UsePrimaryPhoto { get; init; }
}