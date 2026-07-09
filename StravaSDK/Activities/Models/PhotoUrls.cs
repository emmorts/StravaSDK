using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents the available photo URLs in different sizes.
/// </summary>
public record PhotoUrls
{
    /// <summary>
    /// Gets the 100px version of the photo URL.
    /// </summary>
    [JsonPropertyName("100")] public string? Size100 { get; init; }
    
    /// <summary>
    /// Gets the 600px version of the photo URL.
    /// </summary>
    [JsonPropertyName("600")] public string? Size600 { get; init; }
}