namespace StravaSDK.Activities.Models;

/// <summary>
/// Exposes the metadata shared by all typed Strava streams.
/// </summary>
public interface IDataStream
{
    /// <summary>The number of data points in the stream before any downsampling.</summary>
    int OriginalSize { get; set; }
    /// <summary>The resolution of the returned data.</summary>
    StreamResolution Resolution { get; set; }
    /// <summary>The series type of the stream, indicating whether samples are spaced by time or distance.</summary>
    StreamSeriesType SeriesType { get; set; }
}
