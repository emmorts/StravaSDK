using System.Text.Json;
using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;

namespace StravaSDK.Serialization;

public sealed class TolerantActivityTypeConverter : JsonConverter<ActivityType>
{
    public override ActivityType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return ActivityType.Unknown;
        }

        var raw = reader.GetString();
        if (string.IsNullOrEmpty(raw))
        {
            return ActivityType.Unknown;
        }

        return Enum.TryParse<ActivityType>(raw, ignoreCase: false, out var value)
            ? value
            : ActivityType.Unknown;
    }

    public override void Write(Utf8JsonWriter writer, ActivityType value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}
