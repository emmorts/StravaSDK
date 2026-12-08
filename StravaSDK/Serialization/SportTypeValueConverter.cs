using System.Text.Json;
using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;

namespace StravaSDK.Serialization;

/// <summary>
/// Converts <see cref="SportTypeValue"/> to and from the raw Strava sport type string,
/// preserving unknown values instead of failing deserialization.
/// </summary>
public sealed class SportTypeValueConverter : JsonConverter<SportTypeValue>
{
    /// <summary>
    /// Reads a sport type, retaining the raw string and mapping it to a known
    /// <see cref="ActivityType"/> when possible; otherwise <see cref="ActivityType.Unknown"/> is used.
    /// </summary>
    /// <param name="reader">The reader.</param>
    /// <param name="typeToConvert">The type to convert.</param>
    /// <param name="options">The serializer options.</param>
    /// <returns>The parsed sport type, or <c>default</c> for a JSON null.</returns>
    public override SportTypeValue Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return default;
        }

        var raw = reader.GetString() ?? string.Empty;
        var known = Enum.TryParse<ActivityType>(raw, ignoreCase: false, out var value)
            ? value
            : ActivityType.Unknown;

        return new SportTypeValue { Raw = raw, Known = known };
    }

    /// <summary>
    /// Writes the raw sport type string, falling back to the name of the known value when no
    /// raw value is present.
    /// </summary>
    /// <param name="writer">The writer.</param>
    /// <param name="value">The value to write.</param>
    /// <param name="options">The serializer options.</param>
    public override void Write(Utf8JsonWriter writer, SportTypeValue value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(string.IsNullOrEmpty(value.Raw) ? value.Known.ToString() : value.Raw);
    }
}
