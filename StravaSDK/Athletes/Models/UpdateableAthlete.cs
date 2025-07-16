using System.Text.Json.Serialization;

namespace StravaSDK.Athletes.Models;

/// <summary>
/// Represents the updateable properties of an athlete.
/// </summary>
public record UpdateableAthlete
{
    /// <summary>
    /// The athlete's weight in kilograms.
    /// </summary>
    [JsonPropertyName("weight")]
    public decimal? Weight { get; init; }
}