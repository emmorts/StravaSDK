using System.Text.Json.Serialization;

namespace StravaSDK.Common;

/// <summary>
/// A single validation error entry in a Strava error response.
/// </summary>
public record Error
{
    /// <summary>
    /// Gets the resource the error applies to, for example <c>Activity</c>.
    /// </summary>
    [JsonPropertyName("resource")] public required string Resource { get; init; }

    /// <summary>
    /// Gets the name of the offending field.
    /// </summary>
    [JsonPropertyName("field")] public required string Field { get; init; }

    /// <summary>
    /// Gets the error code, for example <c>invalid</c> or <c>missing</c>.
    /// </summary>
    [JsonPropertyName("code")] public required string Code { get; init; }
}