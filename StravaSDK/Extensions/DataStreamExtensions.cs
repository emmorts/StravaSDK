using StravaSDK.Activities.Models;
using StravaSDK.Common;

namespace StravaSDK.Extensions;

public static class DataStreamExtensions
{
    public static List<Coordinates> GetAsCoordinates(this LatLngStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream.Data);
        return stream.Data.Select(p => new Coordinates(p.Latitude, p.Longitude)).ToList();
    }
}
