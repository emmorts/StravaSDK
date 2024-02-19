using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

public class ActivityStreams
{
    [JsonPropertyName("altitude")] public AltitudeStream? Altitude { get; set; }
    [JsonPropertyName("cadence")] public CadenceStream? Cadence { get; set; }
    [JsonPropertyName("distance")] public DistanceStream? Distance { get; set; }
    [JsonPropertyName("heartrate")] public HeartRateStream? HeartRate { get; set; }
    [JsonPropertyName("latlng")] public LatLngStream? LatLng { get; set; }
    [JsonPropertyName("moving")] public MovingStream? Moving { get; set; }
    [JsonPropertyName("watts")] public PowerStream? Power { get; set; }
    [JsonPropertyName("grade_smooth")] public SmoothGradeStream? GradeSmooth { get; set; }
    [JsonPropertyName("velocity_smooth")] public SmoothVelocityStream? VelocitySmooth { get; set; }
    [JsonPropertyName("temp")] public TemperatureStream? Temperature { get; set; }
    [JsonPropertyName("time")] public TimeStream? Time { get; set; }
}