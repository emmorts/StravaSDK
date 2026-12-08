using System.Text.Json.Serialization;

namespace StravaSDK.Segments.Models;

/// <summary>
/// Response model for starring or unstarring a segment.
/// </summary>
public record StarSegmentResponse
{
    /// <summary>
    /// Whether the segment is now starred by the authenticated athlete.
    /// </summary>
    [JsonPropertyName("starred")]
    public bool Starred { get; init; }
}
