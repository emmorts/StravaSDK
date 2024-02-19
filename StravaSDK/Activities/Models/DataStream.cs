using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

public abstract class DataStream<T> : IDataStream
{
    [JsonPropertyName("original_size")] public int OriginalSize { get; set; }
    [JsonPropertyName("resolution")] public StreamResolution Resolution { get; set; }
    [JsonPropertyName("series_type")] public StreamSeriesType SeriesType { get; set; }
    [JsonPropertyName("data")] public required List<T> Data { get; set; }
}