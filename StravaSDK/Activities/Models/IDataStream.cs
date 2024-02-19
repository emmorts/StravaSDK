namespace StravaSDK.Activities.Models;

public interface IDataStream
{
    int OriginalSize { get; set; }
    StreamResolution Resolution { get; set; }
    StreamSeriesType SeriesType { get; set; }
}