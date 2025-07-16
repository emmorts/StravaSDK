using System.Text.Json.Serialization;

namespace StravaSDK.Segments.Models;

/// <summary>
/// Represents a starred segment.
/// </summary>
public record StarredSegment
{
    /// <summary>
    /// The time at which the segment was starred.
    /// </summary>
    [JsonPropertyName("starred_date")]
    public DateTime StarredDate { get; init; }

    /// <summary>
    /// The segment that was starred.
    /// </summary>
    [JsonPropertyName("segment")]
    public SummarySegment Segment { get; init; } = new();
}

/// <summary>
/// Request model for starring or unstarring a segment.
/// </summary>
public record StarSegmentRequest
{
    /// <summary>
    /// Whether to star the segment.
    /// </summary>
    [JsonPropertyName("starred")]
    public bool Starred { get; init; }
}

/// <summary>
/// Response model for starring or unstarring a segment.
/// </summary>
public record StarSegmentResponse
{
    /// <summary>
    /// Whether the segment is starred.
    /// </summary>
    [JsonPropertyName("starred")]
    public bool Starred { get; init; }
}