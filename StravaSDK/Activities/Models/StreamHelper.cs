using StravaSDK.Extensions;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Helper class for working with streams.
/// </summary>
public static class StreamHelper
{
    /// <summary>
    /// Gets the most commonly requested stream types for activities.
    /// </summary>
    /// <returns>Time, distance, latlng, altitude, heartrate, and power streams.</returns>
    public static IEnumerable<StreamType> GetCommonActivityStreamTypes()
    {
        return
        [
            StreamType.Time,
            StreamType.Distance,
            StreamType.Latlng,
            StreamType.Altitude,
            StreamType.Heartrate,
            StreamType.Watts
        ];
    }

    /// <summary>
    /// Gets all available stream types for activities.
    /// </summary>
    /// <returns>All stream types supported for activities.</returns>
    public static IEnumerable<StreamType> GetAllActivityStreamTypes()
    {
        return StreamTypeExtensions.GetActivityStreamTypes();
    }

    /// <summary>
    /// Gets the available stream types for segments (distance, latlng, altitude).
    /// </summary>
    /// <returns>Stream types supported for segments.</returns>
    public static IEnumerable<StreamType> GetSegmentStreamTypes()
    {
        return StreamTypeExtensions.GetSegmentStreamTypes();
    }

    /// <summary>
    /// Gets the available stream types for routes (distance, latlng, altitude).
    /// </summary>
    /// <returns>Stream types supported for routes.</returns>
    public static IEnumerable<StreamType> GetRouteStreamTypes()
    {
        return StreamTypeExtensions.GetRouteStreamTypes();
    }

    /// <summary>
    /// Gets stream types for basic GPS tracking (time, distance, latlng).
    /// </summary>
    /// <returns>Basic GPS stream types.</returns>
    public static IEnumerable<StreamType> GetGpsStreamTypes()
    {
        return
        [
            StreamType.Time,
            StreamType.Distance,
            StreamType.Latlng
        ];
    }

    /// <summary>
    /// Gets stream types for elevation analysis (altitude, grade_smooth).
    /// </summary>
    /// <returns>Elevation-related stream types.</returns>
    public static IEnumerable<StreamType> GetElevationStreamTypes()
    {
        return
        [
            StreamType.Altitude,
            StreamType.GradeSmooth
        ];
    }

    /// <summary>
    /// Gets stream types for performance analysis (heartrate, cadence, watts, temp).
    /// </summary>
    /// <returns>Performance-related stream types.</returns>
    public static IEnumerable<StreamType> GetPerformanceStreamTypes()
    {
        return
        [
            StreamType.Heartrate,
            StreamType.Cadence,
            StreamType.Watts,
            StreamType.Temp
        ];
    }

    /// <summary>
    /// Gets stream types for velocity analysis (velocity_smooth, moving).
    /// </summary>
    /// <returns>Velocity-related stream types.</returns>
    public static IEnumerable<StreamType> GetVelocityStreamTypes()
    {
        return
        [
            StreamType.VelocitySmooth,
            StreamType.Moving
        ];
    }

    /// <summary>
    /// Creates a stream request with validation for the specified context.
    /// </summary>
    /// <param name="streamTypes">The stream types to request.</param>
    /// <param name="context">The context (activity, segment, segment_effort, route).</param>
    /// <returns>The validated stream types.</returns>
    /// <exception cref="ArgumentException">Thrown when invalid stream types are specified for the context.</exception>
    public static IEnumerable<StreamType> ValidateAndCreateStreamRequest(IEnumerable<StreamType> streamTypes, string context)
    {
        var streamTypesArray = streamTypes.Where(t => t != StreamType.Unknown).ToArray();

        if (streamTypesArray.Length == 0)
        {
            throw new ArgumentException("At least one stream type must be specified", nameof(streamTypes));
        }

        if (!StreamTypeExtensions.ValidateStreamTypes(streamTypesArray, context))
        {
            var supportedTypes = context.ToLowerInvariant() switch
            {
                "activity" => StreamTypeExtensions.GetActivityStreamTypes(),
                "segment" => StreamTypeExtensions.GetSegmentStreamTypes(),
                "segment_effort" => StreamTypeExtensions.GetSegmentEffortStreamTypes(),
                "route" => StreamTypeExtensions.GetRouteStreamTypes(),
                _ => throw new ArgumentException($"Unknown context: {context}", nameof(context))
            };

            throw new ArgumentException($"Invalid stream types for {context}. Supported types: {string.Join(", ", supportedTypes)}", nameof(streamTypes));
        }

        return streamTypesArray;
    }
}