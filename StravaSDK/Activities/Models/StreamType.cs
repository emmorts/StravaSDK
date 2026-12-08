using System.Text.Json.Serialization;
using StravaSDK.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// The type of a Strava stream. Unrecognized values are mapped to <see cref="Unknown"/>
/// by the tolerant enum converter.
/// </summary>
[JsonConverter(typeof(TolerantEnumConverter<StreamType>))]
public enum StreamType
{
    /// <summary>An unknown or unrecognized stream type.</summary>
    Unknown,
    /// <summary>Time from the start of the activity, in seconds.</summary>
    Time,
    /// <summary>Cumulative distance, in metres.</summary>
    Distance,
    /// <summary>Latitude and longitude coordinates in decimal degrees.</summary>
    Latlng,
    /// <summary>Altitude, in metres.</summary>
    Altitude,
    /// <summary>Smoothed velocity, in metres per second.</summary>
    VelocitySmooth,
    /// <summary>Heart rate, in beats per minute.</summary>
    Heartrate,
    /// <summary>Cadence, in revolutions per minute.</summary>
    Cadence,
    /// <summary>Power, in watts.</summary>
    Watts,
    /// <summary>Temperature, in degrees Celsius.</summary>
    Temp,
    /// <summary>Whether the athlete was moving at each sample.</summary>
    Moving,
    /// <summary>Smoothed grade, in percent.</summary>
    GradeSmooth
}
