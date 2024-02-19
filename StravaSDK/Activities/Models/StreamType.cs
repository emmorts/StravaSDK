using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StreamType
{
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