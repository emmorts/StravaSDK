using System.Text.Json;
using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;

namespace StravaSDK.Serialization;

/// <summary>
/// Deserializes Strava latlng stream points from [latitude, longitude] JSON arrays.
/// </summary>
public sealed class LatLngJsonConverter : JsonConverter<LatLng>
{
    public override LatLng Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            throw new JsonException("Expected a JSON array for LatLng.");
        }

        reader.Read();
        var latitude = reader.GetDecimal();
        reader.Read();
        var longitude = reader.GetDecimal();
        reader.Read();

        if (reader.TokenType != JsonTokenType.EndArray)
        {
            throw new JsonException("LatLng array must contain exactly two decimal values.");
        }

        return new LatLng(latitude, longitude);
    }

    public override void Write(Utf8JsonWriter writer, LatLng value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        writer.WriteNumberValue(value.Latitude);
        writer.WriteNumberValue(value.Longitude);
        writer.WriteEndArray();
    }
}
