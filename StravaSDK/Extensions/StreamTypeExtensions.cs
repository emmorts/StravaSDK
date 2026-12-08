using StravaSDK.Activities.Models;

namespace StravaSDK.Extensions;

/// <summary>
/// Extension methods for <see cref="StreamType"/>, including conversion to Strava query values
/// and the stream types supported by each endpoint.
/// </summary>
public static class StreamTypeExtensions
{
    /// <summary>
    /// Converts the stream type to the value Strava expects in the <c>keys</c> query parameter,
    /// for example <c>velocity_smooth</c>.
    /// </summary>
    /// <param name="streamType">The stream type.</param>
    /// <returns>The Strava query value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown for <see cref="StreamType.Unknown"/> or an undefined value.</exception>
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
            StreamType.Unknown => throw new ArgumentOutOfRangeException(nameof(streamType), streamType, "Unknown stream type cannot be sent to the API."),
            _ => throw new ArgumentOutOfRangeException(nameof(streamType), streamType, null)
        };
    }
    
    /// <summary>
    /// Gets every stream type except <see cref="StreamType.Unknown"/>.
    /// </summary>
    /// <returns>All defined stream types.</returns>
    public static IEnumerable<StreamType> GetAllStreamTypes()
    {
        return Enum.GetValues<StreamType>().Where(t => t != StreamType.Unknown);
    }

    /// <summary>
    /// Gets the stream types that are supported for activity streams.
    /// </summary>
    /// <returns>All stream types supported for activities.</returns>
    public static IEnumerable<StreamType> GetActivityStreamTypes()
    {
        return GetAllStreamTypes();
    }

    /// <summary>
    /// Gets the stream types that are supported for segment streams.
    /// </summary>
    /// <returns>Only distance, latlng, and altitude are supported for segments.</returns>
    public static IEnumerable<StreamType> GetSegmentStreamTypes()
    {
        return new[] { StreamType.Distance, StreamType.Latlng, StreamType.Altitude };
    }

    /// <summary>
    /// Gets the stream types that are supported for segment effort streams.
    /// </summary>
    /// <returns>All stream types supported for segment efforts.</returns>
    public static IEnumerable<StreamType> GetSegmentEffortStreamTypes()
    {
        return GetAllStreamTypes();
    }

    /// <summary>
    /// Gets the stream types that are supported for route streams.
    /// </summary>
    /// <returns>Only distance, latlng, and altitude are supported for routes.</returns>
    public static IEnumerable<StreamType> GetRouteStreamTypes()
    {
        return new[] { StreamType.Distance, StreamType.Latlng, StreamType.Altitude };
    }

    /// <summary>
    /// Validates that the specified stream types are supported for the given context.
    /// </summary>
    /// <param name="streamTypes">The stream types to validate.</param>
    /// <param name="context">The context (activity, segment, segment_effort, route).</param>
    /// <returns>True if all stream types are supported, false otherwise.</returns>
    public static bool ValidateStreamTypes(IEnumerable<StreamType> streamTypes, string context)
    {
        var supportedTypes = context.ToLowerInvariant() switch
        {
            "activity" => GetActivityStreamTypes(),
            "segment" => GetSegmentStreamTypes(),
            "segment_effort" => GetSegmentEffortStreamTypes(),
            "route" => GetRouteStreamTypes(),
            _ => throw new ArgumentException($"Unknown context: {context}", nameof(context))
        };

        return streamTypes.All(supportedTypes.Contains);
    }
}