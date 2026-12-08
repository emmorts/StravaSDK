using System.Text.Json;
using System.Text.Json.Serialization;

namespace StravaSDK.Serialization;

/// <summary>
/// Converts enum values case-insensitively and falls back to the <c>Unknown</c> member (or the
/// default value when no such member exists) for unrecognized or null input.
/// </summary>
/// <typeparam name="TEnum">The enum type.</typeparam>
public sealed class TolerantEnumConverter<TEnum> : JsonConverter<TEnum>
    where TEnum : struct, Enum
{
    /// <summary>
    /// Reads an enum value, returning the fallback value for JSON null, an empty string,
    /// or a name that does not match any enum member.
    /// </summary>
    /// <param name="reader">The reader.</param>
    /// <param name="typeToConvert">The type to convert.</param>
    /// <param name="options">The serializer options.</param>
    /// <returns>The parsed enum value, or the fallback value.</returns>
    public override TEnum Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return GetFallback();
        }

        var raw = reader.GetString();
        if (string.IsNullOrEmpty(raw))
        {
            return GetFallback();
        }

        return Enum.TryParse<TEnum>(raw, ignoreCase: true, out var value)
            ? value
            : GetFallback();
    }

    /// <summary>
    /// Writes the enum value using its member name.
    /// </summary>
    /// <param name="writer">The writer.</param>
    /// <param name="value">The value to write.</param>
    /// <param name="options">The serializer options.</param>
    public override void Write(Utf8JsonWriter writer, TEnum value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }

    private static TEnum GetFallback()
    {
        return Enum.TryParse<TEnum>("Unknown", out var unknown)
            ? unknown
            : default;
    }
}
