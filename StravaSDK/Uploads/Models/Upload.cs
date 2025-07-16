using System.Text.Json.Serialization;
using StravaSDK.Common;

namespace StravaSDK.Uploads.Models;

/// <summary>
/// Represents an upload of an activity file to Strava.
/// </summary>
public record Upload
{
    /// <summary>
    /// The unique identifier of the upload.
    /// </summary>
    [JsonPropertyName("id")]
    public long Id { get; init; }

    /// <summary>
    /// The string representation of the upload identifier.
    /// </summary>
    [JsonPropertyName("id_str")]
    public string? IdStr { get; init; }

    /// <summary>
    /// The external identifier of the upload.
    /// </summary>
    [JsonPropertyName("external_id")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// The error message if the upload failed.
    /// </summary>
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    /// <summary>
    /// The current status of the upload.
    /// </summary>
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The identifier of the activity created from this upload.
    /// </summary>
    [JsonPropertyName("activity_id")]
    public long? ActivityId { get; init; }
}