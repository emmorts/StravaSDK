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
    /// The string representation of the upload identifier, recommended for consumers that cannot safely represent 64-bit integers.
    /// </summary>
    [JsonPropertyName("id_str")]
    public string? IdStr { get; init; }

    /// <summary>
    /// The external identifier supplied when the upload was created.
    /// </summary>
    [JsonPropertyName("external_id")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// The error message describing why processing failed, or <c>null</c> when no error has occurred.
    /// </summary>
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    /// <summary>
    /// The processing status of the upload as reported by Strava.
    /// </summary>
    /// <remarks>Processing runs asynchronously after upload; this value changes as Strava works through the file.</remarks>
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The identifier of the activity created from this upload, or <c>null</c> until processing has created one.
    /// </summary>
    [JsonPropertyName("activity_id")]
    public long? ActivityId { get; init; }
}
