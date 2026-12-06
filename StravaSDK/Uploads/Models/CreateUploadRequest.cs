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
    /// The name of the file being uploaded.
    /// </summary>
    public string FileName { get; set; } = null!;

    /// <summary>
    /// The desired name of the resulting activity.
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
    /// The format of the uploaded file.
    /// </summary>
    public DataType? DataType { get; set; }

    /// <summary>
    /// The desired external identifier of the resulting activity.
    /// </summary>
    public string? ExternalId { get; set; }

    /// <summary>
    /// Overrides sport type detected from file. Case-sensitive PascalCase values (e.g. GravelRide).
    /// </summary>
    public string? SportType { get; set; }

    /// <summary>
    /// Deprecated: prefer SportType. Ignored when SportType is set.
    /// </summary>
    public string? ActivityType { get; set; }
}

/// <summary>
/// Represents the supported data types for uploads.
/// </summary>
public enum DataType
{
    /// <summary>
    /// FIT file format.
    /// </summary>
    Fit,

    /// <summary>
    /// Compressed FIT file format.
    /// </summary>
    FitGz,

    /// <summary>
    /// TCX file format.
    /// </summary>
    Tcx,

    /// <summary>
    /// Compressed TCX file format.
    /// </summary>
    TcxGz,

    /// <summary>
    /// GPX file format.
    /// </summary>
    Gpx,

    /// <summary>
    /// Compressed GPX file format.
    /// </summary>
    GpxGz,

    /// <summary>
    /// JSON file format for strength training activities.
    /// </summary>
    Json
}
