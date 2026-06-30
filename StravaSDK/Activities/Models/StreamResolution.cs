using System.Text.Json.Serialization;
using StravaSDK.Serialization;

namespace StravaSDK.Activities.Models;

[JsonConverter(typeof(TolerantEnumConverter<StreamResolution>))]
public enum StreamResolution
{
    Unknown,
    Low,
    Medium,
    High
}
