using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StreamSeriesType
{
    Time,
    Distance
}