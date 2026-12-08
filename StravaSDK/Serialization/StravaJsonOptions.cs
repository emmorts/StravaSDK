using System.Text.Json;
using System.Text.Json.Serialization;
using StravaSDK.Activities.Models;

namespace StravaSDK.Serialization;

/// <summary>
/// Shared JSON serialization options for all Strava API clients.
/// </summary>
public static class StravaJsonOptions
{
    /// <summary>
    /// Gets the shared options instance used by all Strava API clients.
    /// </summary>
    public static JsonSerializerOptions Default { get; } = Create();

    /// <summary>
    /// Creates a new options instance configured for Strava payloads: case-insensitive property
    /// names, snake_case naming, null values omitted when writing, numbers accepted from JSON
    /// strings, and latlng array conversion.
    /// </summary>
    /// <returns>A new options instance.</returns>
    public static JsonSerializerOptions Create()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };

        options.Converters.Add(new LatLngJsonConverter());
        return options;
    }
}
