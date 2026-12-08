using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents a typed Strava stream: a sequence of values recorded at regular intervals
/// together with its size and resolution metadata.
/// </summary>
/// <typeparam name="T">The type of the values in the stream.</typeparam>
public abstract class DataStream<T> : IDataStream
{
    /// <summary>The number of data points in the stream before any downsampling.</summary>
    [JsonPropertyName("original_size")] public int OriginalSize { get; set; }
    /// <summary>The resolution of the returned data.</summary>
    [JsonPropertyName("resolution")] public StreamResolution Resolution { get; set; }
    /// <summary>The series type of the stream, indicating whether samples are spaced by time or distance.</summary>
    [JsonPropertyName("series_type")] public StreamSeriesType SeriesType { get; set; }
    /// <summary>The stream values.</summary>
    [JsonPropertyName("data")] public required List<T> Data { get; set; }
}
