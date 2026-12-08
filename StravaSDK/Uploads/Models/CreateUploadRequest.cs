using StravaSDK.Activities.Models;

namespace StravaSDK.Uploads.Models;

/// <summary>
/// Represents a request to create a new upload.
/// </summary>
public class CreateUploadRequest
{
    /// <summary>
    /// The file to upload. This should be a stream containing the activity data.
    /// </summary>
    public Stream File { get; set; } = null!;

    /// <summary>
    /// The name of the file being uploaded, sent in the multipart form as the file name.
    /// </summary>
    public string FileName { get; set; } = null!;

    /// <summary>
    /// The desired name of the resulting activity. When null, Strava's default name is used.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The desired description of the resulting activity.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Whether the resulting activity should be marked as having been performed on a trainer.
    /// </summary>
    public bool? Trainer { get; set; }

    /// <summary>
    /// Whether the resulting activity should be tagged as a commute.
    /// </summary>
    public bool? Commute { get; set; }

    /// <summary>
    /// Sets the resulting activity's visibility to <c>followers_only</c> or <c>only_me</c>.
    /// </summary>
    public string? Visibility { get; set; }

    /// <summary>
    /// Activity tags to set on the resulting activity. Cannot be combined with <see cref="Commute"/>.
    /// </summary>
    public ActivityTags? Tags { get; set; }

    /// <summary>
    /// The format of the uploaded file. When null, the format parameter is omitted and Strava determines the format.
    /// </summary>
    public DataType? DataType { get; set; }

    /// <summary>
    /// The desired external identifier of the resulting activity.
    /// </summary>
    public string? ExternalId { get; set; }

    /// <summary>
    /// Overrides the sport type detected from the file, using case-sensitive PascalCase values (for example <c>GravelRide</c>).
    /// </summary>
    public string? SportType { get; set; }

    /// <summary>
    /// Deprecated: prefer <see cref="SportType"/>. Ignored when <see cref="SportType"/> is set.
    /// </summary>
    public string? ActivityType { get; set; }
}

/// <summary>
/// Represents the supported data types for uploads.
/// </summary>
public enum DataType
{
    /// <summary>
    /// FIT file format, sent to Strava as <c>fit</c>.
    /// </summary>
    Fit,

    /// <summary>
    /// Compressed FIT file format, sent to Strava as <c>fit.gz</c>.
    /// </summary>
    FitGz,

    /// <summary>
    /// TCX file format, sent to Strava as <c>tcx</c>.
    /// </summary>
    Tcx,

    /// <summary>
    /// Compressed TCX file format, sent to Strava as <c>tcx.gz</c>.
    /// </summary>
    TcxGz,

    /// <summary>
    /// GPX file format, sent to Strava as <c>gpx</c>.
    /// </summary>
    Gpx,

    /// <summary>
    /// Compressed GPX file format, sent to Strava as <c>gpx.gz</c>.
    /// </summary>
    GpxGz,

    /// <summary>
    /// JSON file format for strength training activities, sent to Strava as <c>json</c>.
    /// </summary>
    Json
}
