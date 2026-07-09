using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents primary photo information for an activity.
/// </summary>
public record PhotosSummaryPrimary
{
    /// <summary>
    /// Gets the photo ID.
    /// </summary>
    [JsonPropertyName("id")] public long Id { get; init; }
    
    /// <summary>
    /// Gets the photo source.
    /// </summary>
    [JsonPropertyName("source")] public int Source { get; init; }
    
    /// <summary>
    /// Gets the unique photo identifier.
    /// </summary>
    [JsonPropertyName("unique_id")] public string? UniqueId { get; init; }
    
    /// <summary>
    /// Gets the available photo URLs in different sizes.
    /// </summary>
    [JsonPropertyName("urls")] public PhotoUrls? Urls { get; init; }
    
    /// <summary>
    /// Gets the media type of the photo.
    /// </summary>
    [JsonPropertyName("media_type")] public int MediaType { get; init; }
}