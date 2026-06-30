using System.Text.Json;
using System.Text.Json.Serialization;

namespace StravaSDK.Serialization;

public sealed class TolerantEnumConverter<TEnum> : JsonConverter<TEnum>
    where TEnum : struct, Enum
{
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
