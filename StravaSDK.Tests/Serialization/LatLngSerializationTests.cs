using System.Text.Json;
using StravaSDK.Activities.Models;
using StravaSDK.Extensions;
using StravaSDK.Serialization;

namespace StravaSDK.Tests.Serialization;

[TestFixture]
public class LatLngSerializationTests
{
    [Test]
    public void DeserializeLatLngStream_ParsesCoordinatePairs()
    {
        const string json = """
            {
              "data": [[51.5, -0.1], [51.51, -0.11]],
              "series_type": "distance",
              "original_size": 2,
              "resolution": "high"
            }
            """;

        var stream = JsonSerializer.Deserialize<LatLngStream>(json, StravaJsonOptions.Default);

        Assert.That(stream, Is.Not.Null);
        Assert.That(stream!.Data, Has.Count.EqualTo(2));
        Assert.That(stream.Data[0].Latitude, Is.EqualTo(51.5m));
        Assert.That(stream.Data[0].Longitude, Is.EqualTo(-0.1m));
        Assert.That(stream.Data[1].Latitude, Is.EqualTo(51.51m));
        Assert.That(stream.Data[1].Longitude, Is.EqualTo(-0.11m));
    }

    [Test]
    public void GetAsCoordinates_MapsLatLngToCoordinates()
    {
        var stream = new LatLngStream
        {
            Data =
            [
                new LatLng(51.5m, -0.1m),
                new LatLng(51.51m, -0.11m)
            ]
        };

        var coordinates = stream.GetAsCoordinates();

        Assert.That(coordinates, Has.Count.EqualTo(2));
        Assert.That(coordinates[0].Latitude, Is.EqualTo(51.5m));
        Assert.That(coordinates[0].Longitude, Is.EqualTo(-0.1m));
    }
}
