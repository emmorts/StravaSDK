using StravaSDK.Activities.Models;

namespace StravaSDK.Extensions;

/// <summary>
/// Extension methods for ActivityStreams.
/// </summary>
public static class ActivityStreamsExtensions
{
    /// <summary>
    /// Gets all available stream types from the ActivityStreams object.
    /// </summary>
    /// <param name="streams">The ActivityStreams object.</param>
    /// <returns>An enumerable of stream types that contain data.</returns>
    public static IEnumerable<StreamType> GetAvailableStreamTypes(this ActivityStreams streams)
    {
        var availableTypes = new List<StreamType>();

        if (streams.Time != null) availableTypes.Add(StreamType.Time);
        if (streams.Distance != null) availableTypes.Add(StreamType.Distance);
        if (streams.LatLng != null) availableTypes.Add(StreamType.Latlng);
        if (streams.Altitude != null) availableTypes.Add(StreamType.Altitude);
        if (streams.VelocitySmooth != null) availableTypes.Add(StreamType.VelocitySmooth);
        if (streams.HeartRate != null) availableTypes.Add(StreamType.Heartrate);
        if (streams.Cadence != null) availableTypes.Add(StreamType.Cadence);
        if (streams.Power != null) availableTypes.Add(StreamType.Watts);
        if (streams.Temperature != null) availableTypes.Add(StreamType.Temp);
        if (streams.Moving != null) availableTypes.Add(StreamType.Moving);
        if (streams.GradeSmooth != null) availableTypes.Add(StreamType.GradeSmooth);

        return availableTypes;
    }

    /// <summary>
    /// Checks if the ActivityStreams object contains the specified stream type.
    /// </summary>
    /// <param name="streams">The ActivityStreams object.</param>
    /// <param name="streamType">The stream type to check for.</param>
    /// <returns>True if the stream type is available, false otherwise.</returns>
    public static bool HasStreamType(this ActivityStreams streams, StreamType streamType)
    {
        return streamType switch
        {
            StreamType.Time => streams.Time != null,
            StreamType.Distance => streams.Distance != null,
            StreamType.Latlng => streams.LatLng != null,
            StreamType.Altitude => streams.Altitude != null,
            StreamType.VelocitySmooth => streams.VelocitySmooth != null,
            StreamType.Heartrate => streams.HeartRate != null,
            StreamType.Cadence => streams.Cadence != null,
            StreamType.Watts => streams.Power != null,
            StreamType.Temp => streams.Temperature != null,
            StreamType.Moving => streams.Moving != null,
            StreamType.GradeSmooth => streams.GradeSmooth != null,
            _ => false
        };
    }

    /// <summary>
    /// Gets the data count for the streams (assumes all streams have the same length).
    /// </summary>
    /// <param name="streams">The ActivityStreams object.</param>
    /// <returns>The number of data points in the streams, or 0 if no streams are available.</returns>
    public static int GetDataCount(this ActivityStreams streams)
    {
        // Try to get count from the first available stream
        if (streams.Time?.Data.Count > 0) return streams.Time.Data.Count;
        if (streams.Distance?.Data.Count > 0) return streams.Distance.Data.Count;
        if (streams.LatLng?.Data.Count > 0) return streams.LatLng.Data.Count;
        if (streams.Altitude?.Data.Count > 0) return streams.Altitude.Data.Count;
        if (streams.VelocitySmooth?.Data.Count > 0) return streams.VelocitySmooth.Data.Count;
        if (streams.HeartRate?.Data.Count > 0) return streams.HeartRate.Data.Count;
        if (streams.Cadence?.Data.Count > 0) return streams.Cadence.Data.Count;
        if (streams.Power?.Data.Count > 0) return streams.Power.Data.Count;
        if (streams.Temperature?.Data.Count > 0) return streams.Temperature.Data.Count;
        if (streams.Moving?.Data.Count > 0) return streams.Moving.Data.Count;
        if (streams.GradeSmooth?.Data.Count > 0) return streams.GradeSmooth.Data.Count;

        return 0;
    }

    /// <summary>
    /// Checks if the ActivityStreams object is empty (contains no stream data).
    /// </summary>
    /// <param name="streams">The ActivityStreams object.</param>
    /// <returns>True if no streams contain data, false otherwise.</returns>
    public static bool IsEmpty(this ActivityStreams streams)
    {
        return !GetAvailableStreamTypes(streams).Any();
    }

    /// <summary>
    /// Gets a summary of the available streams.
    /// </summary>
    /// <param name="streams">The ActivityStreams object.</param>
    /// <returns>A string describing the available streams.</returns>
    public static string GetStreamsSummary(this ActivityStreams streams)
    {
        var availableTypes = GetAvailableStreamTypes(streams);
        var count = GetDataCount(streams);

        if (!availableTypes.Any())
        {
            return "No streams available";
        }

        return $"Available streams: {string.Join(", ", availableTypes)} ({count} data points)";
    }
}