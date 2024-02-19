using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum StreamResolution
{
    Low,
    Medium,
    High
}