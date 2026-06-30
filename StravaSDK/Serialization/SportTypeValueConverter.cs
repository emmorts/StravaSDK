using System.Text.Json;
using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;

namespace StravaSDK.Serialization;

public sealed class SportTypeValueConverter : JsonConverter<SportTypeValue>
{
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

    public override void Write(Utf8JsonWriter writer, SportTypeValue value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(string.IsNullOrEmpty(value.Raw) ? value.Known.ToString() : value.Raw);
    }
}
