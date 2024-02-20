using StravaSDK.Activities.Models;

namespace StravaSDK.Extensions;

public static class StreamTypeExtensions
{
    public static string ToQueryString(this StreamType streamType)
    {
        return streamType switch
        {
            StreamType.Time => "time",
            StreamType.Distance => "distance",
            StreamType.Latlng => "latlng",
            StreamType.Altitude => "altitude",
            StreamType.VelocitySmooth => "velocity_smooth",
            StreamType.Heartrate => "heartrate",
            StreamType.Cadence => "cadence",
            StreamType.Watts => "watts",
            StreamType.Temp => "temp",
            StreamType.Moving => "moving",
            StreamType.GradeSmooth => "grade_smooth",
            _ => throw new ArgumentOutOfRangeException(nameof(streamType), streamType, null)
        };
    }
    
    public static IEnumerable<StreamType> GetAllStreamTypes()
    {
        return Enum.GetValues<StreamType>();
    }
}