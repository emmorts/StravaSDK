using System.Text.Json;
using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;

namespace StravaSDK.Serialization;

/// <summary>
/// Serializes and deserializes Strava latlng stream points as <c>[latitude, longitude]</c> JSON arrays.
/// </summary>
public sealed class LatLngJsonConverter : JsonConverter<LatLng>
{
    /// <summary>
    /// Reads a latlng point from a JSON array containing exactly a latitude and a longitude.
    /// </summary>
    /// <param name="reader">The reader positioned at the start of the array.</param>
    /// <param name="typeToConvert">The type to convert.</param>
    /// <param name="options">The serializer options.</param>
    /// <returns>The parsed point.</returns>
    /// <exception cref="JsonException">Thrown when the value is not a JSON array or does not contain exactly latitude and longitude.</exception>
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

    /// <summary>
    /// Writes a latlng point as a two-element JSON array of latitude and longitude.
    /// </summary>
    /// <param name="writer">The writer.</param>
    /// <param name="value">The point to write.</param>
    /// <param name="options">The serializer options.</param>
    public override void Write(Utf8JsonWriter writer, LatLng value, JsonSerializerOptions options)
    {
        writer.WriteStartArray();
        writer.WriteNumberValue(value.Latitude);
        writer.WriteNumberValue(value.Longitude);
        writer.WriteEndArray();
    }
}
