using StravaSDK.Activities.Models;
using StravaSDK.Common;

namespace StravaSDK.Extensions;

/// <summary>
/// Extension methods for Strava data streams.
/// </summary>
public static class DataStreamExtensions
{
    /// <summary>
    /// Converts a latlng stream into a list of geographic coordinates.
    /// </summary>
    /// <param name="stream">The latlng stream.</param>
    /// <returns>The stream points as <see cref="Coordinates"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the stream data is <c>null</c>.</exception>
    public static List<Coordinates> GetAsCoordinates(this LatLngStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream.Data);
        return stream.Data.Select(p => new Coordinates(p.Latitude, p.Longitude)).ToList();
    }
}
