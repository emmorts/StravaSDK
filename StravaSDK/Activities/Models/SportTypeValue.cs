using System.Text.Json.Serialization;
using StravaSDK.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// Represents a sport type value that preserves the raw value returned by Strava while
/// exposing a mapped <see cref="ActivityType"/> when the value is known.
/// </summary>
[JsonConverter(typeof(SportTypeValueConverter))]
public readonly record struct SportTypeValue
{
    /// <summary>The raw sport type string returned by Strava.</summary>
    public string Raw { get; init; }

    /// <summary>The known activity type mapped from the raw value, or <see cref="ActivityType.Unknown"/>.</summary>
    public ActivityType Known { get; init; }

    /// <summary>Whether the raw value maps to a known <see cref="ActivityType"/>.</summary>
    public bool IsKnown => Known != ActivityType.Unknown;

    /// <summary>Converts the sport type value to its known <see cref="ActivityType"/>.</summary>
    /// <param name="value">The sport type value to convert.</param>
    public static implicit operator ActivityType(SportTypeValue value) => value.Known;

    /// <summary>Creates a sport type value from a known <see cref="ActivityType"/>.</summary>
    /// <param name="activityType">The known activity type.</param>
    /// <returns>A sport type value whose raw value is the enum member name.</returns>
    public static SportTypeValue FromKnown(ActivityType activityType) =>
        new() { Raw = activityType.ToString(), Known = activityType };
}
