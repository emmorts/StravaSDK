using System.Text.Json.Serialization;
using StravaSDK.Serialization;

namespace StravaSDK.Activities.Models;

[JsonConverter(typeof(SportTypeValueConverter))]
public readonly record struct SportTypeValue
{
    public string Raw { get; init; }

    public ActivityType Known { get; init; }

    public bool IsKnown => Known != ActivityType.Unknown;

    public static implicit operator ActivityType(SportTypeValue value) => value.Known;

    public static SportTypeValue FromKnown(ActivityType activityType) =>
        new() { Raw = activityType.ToString(), Known = activityType };
}
