using System.Text.Json.Serialization;

namespace StravaSDK.Athletes.Models;

/// <summary>
/// Represents the properties of an athlete that can be updated.
/// </summary>
public record UpdateableAthlete
{
    /// <summary>
    /// The athlete's weight in kilograms. Required by the Strava API when updating an athlete.
    /// </summary>
    [JsonPropertyName("weight")]
    public decimal? Weight { get; init; }
}