using System.Text.Json.Serialization;

namespace StravaSDK.Athletes.Models;

/// <summary>
/// Represents the athlete's heart rate and power zones.
/// </summary>
public record Zones
{
    /// <summary>
    /// The athlete's heart rate zones.
    /// </summary>
    [JsonPropertyName("heart_rate")]
    public HeartRateZones? HeartRate { get; init; }

    /// <summary>
    /// The athlete's power zones.
    /// </summary>
    [JsonPropertyName("power")]
    public PowerZones? Power { get; init; }
}

/// <summary>
/// Represents the athlete's heart rate zones.
/// </summary>
public record HeartRateZones
{
    /// <summary>
    /// Whether the athlete has set custom heart rate zones rather than using the defaults.
    /// </summary>
    [JsonPropertyName("custom_zones")]
    public bool CustomZones { get; init; }

    /// <summary>
    /// The heart rate zones.
    /// </summary>
    [JsonPropertyName("zones")]
    public List<HeartRateZone> Zones { get; init; } = [];
}

/// <summary>
/// Represents a single heart rate zone.
/// </summary>
public record HeartRateZone
{
    /// <summary>
    /// The minimum heart rate for this zone, in beats per minute.
    /// </summary>
    [JsonPropertyName("min")]
    public int Min { get; init; }

    /// <summary>
    /// The maximum heart rate for this zone, in beats per minute.
    /// </summary>
    [JsonPropertyName("max")]
    public int Max { get; init; }
}

/// <summary>
/// Represents the athlete's power zones.
/// </summary>
public record PowerZones
{
    /// <summary>
    /// The power zones.
    /// </summary>
    [JsonPropertyName("zones")]
    public List<PowerZone> Zones { get; init; } = [];
}

/// <summary>
/// Represents a single power zone.
/// </summary>
public record PowerZone
{
    /// <summary>
    /// The minimum power for this zone, in watts.
    /// </summary>
    [JsonPropertyName("min")]
    public int Min { get; init; }

    /// <summary>
    /// The maximum power for this zone, in watts.
    /// </summary>
    [JsonPropertyName("max")]
    public int Max { get; init; }
}