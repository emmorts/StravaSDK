using System.Text.Json.Serialization;
using StravaSDK.Serialization;

namespace StravaSDK.Activities.Models;

[JsonConverter(typeof(TolerantEnumConverter<StreamType>))]
public enum StreamType
{
    Unknown,
    Time,
    Distance,
    Latlng,
    Altitude,
    VelocitySmooth,
    Heartrate,
    Cadence,
    Watts,
    Temp,
    Moving,
    GradeSmooth
}
