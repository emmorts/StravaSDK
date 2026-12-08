using System.Text.Json.Serialization;
using StravaSDK.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// The resolution of a returned stream. Higher resolutions retain more samples.
/// Unrecognized values are mapped to <see cref="Unknown"/> by the tolerant enum converter.
/// </summary>
[JsonConverter(typeof(TolerantEnumConverter<StreamResolution>))]
public enum StreamResolution
{
    /// <summary>An unknown or unrecognized resolution.</summary>
    Unknown,
    /// <summary>Low resolution, with the fewest samples.</summary>
    Low,
    /// <summary>Medium resolution.</summary>
    Medium,
    /// <summary>High resolution, retaining the most samples.</summary>
    High
}
