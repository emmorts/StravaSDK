using StravaSDK.Activities.Models;
using StravaSDK.Common;

namespace StravaSDK.Extensions;

public static class DataStreamExtensions
{
    public static List<Coordinates> GetAsCoordinates(this LatLngStream stream)
    {
        var coordinates = new List<Coordinates>();
        for (var i = 0; i < stream.Data.Count; i += 2)
        {
            var coordinateArray = stream.Data[i];
            if (coordinateArray.Count != 2)
            {
                throw new Exception("Invalid coordinate array");
            }
            
            coordinates.Add(new Coordinates(coordinateArray[0], coordinateArray[1]));
        }

        return coordinates;
    }
}