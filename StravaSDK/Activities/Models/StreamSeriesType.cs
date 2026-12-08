using System.Text.Json.Serialization;
using StravaSDK.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// The series type of a stream, indicating whether samples are spaced by time or distance.
/// Unrecognized values are mapped to <see cref="Unknown"/> by the tolerant enum converter.
/// </summary>
[JsonConverter(typeof(TolerantEnumConverter<StreamSeriesType>))]
public enum StreamSeriesType
{
    /// <summary>An unknown or unrecognized series type.</summary>
    Unknown,
    /// <summary>Samples are spaced by time.</summary>
    Time,
    /// <summary>Samples are spaced by distance.</summary>
    Distance
}
