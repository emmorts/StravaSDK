using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents the streams returned for an activity, keyed by stream type.
/// A property is <see langword="null"/> when the corresponding stream was not requested or has no data.
/// </summary>
public class ActivityStreams
{
    /// <summary>The altitude stream, in metres.</summary>
    [JsonPropertyName("altitude")] public AltitudeStream? Altitude { get; set; }
    /// <summary>The cadence stream, in revolutions per minute.</summary>
    [JsonPropertyName("cadence")] public CadenceStream? Cadence { get; set; }
    /// <summary>The cumulative distance stream, in metres.</summary>
    [JsonPropertyName("distance")] public DistanceStream? Distance { get; set; }
    /// <summary>The heart rate stream, in beats per minute.</summary>
    [JsonPropertyName("heartrate")] public HeartRateStream? HeartRate { get; set; }
    /// <summary>The latitude/longitude stream.</summary>
    [JsonPropertyName("latlng")] public LatLngStream? LatLng { get; set; }
    /// <summary>The moving stream, indicating whether the athlete was moving at each sample.</summary>
    [JsonPropertyName("moving")] public MovingStream? Moving { get; set; }
    /// <summary>The power stream, in watts.</summary>
    [JsonPropertyName("watts")] public PowerStream? Power { get; set; }
    /// <summary>The smoothed grade stream, in percent.</summary>
    [JsonPropertyName("grade_smooth")] public SmoothGradeStream? GradeSmooth { get; set; }
    /// <summary>The smoothed velocity stream, in metres per second.</summary>
    [JsonPropertyName("velocity_smooth")] public SmoothVelocityStream? VelocitySmooth { get; set; }
    /// <summary>The temperature stream, in degrees Celsius.</summary>
    [JsonPropertyName("temp")] public TemperatureStream? Temperature { get; set; }
    /// <summary>The time stream, in seconds from the start of the activity.</summary>
    [JsonPropertyName("time")] public TimeStream? Time { get; set; }
}
