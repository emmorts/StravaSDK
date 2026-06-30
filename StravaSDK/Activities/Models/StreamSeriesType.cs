using System.Text.Json.Serialization;
using StravaSDK.Serialization;

namespace StravaSDK.Activities.Models;

[JsonConverter(typeof(TolerantEnumConverter<StreamSeriesType>))]
public enum StreamSeriesType
{
    Unknown,
    Time,
    Distance
}
