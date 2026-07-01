using System.Text.Json;
using StravaSDK.Activities.Models;

namespace StravaSDK.Tests.Serialization;

public class ActivityTypeSerializationTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    [Test]
    public void DeserializeSummaryActivity_WithKnownSportType_ParsesSportType()
    {
        const string json = """
            {
              "id": 1,
              "type": "Run",
              "sport_type": "TrailRun"
            }
            """;

        var activity = JsonSerializer.Deserialize<SummaryActivity>(json, JsonOptions);

        Assert.That(activity, Is.Not.Null);
        Assert.That(activity!.SportType.Known, Is.EqualTo(ActivityType.TrailRun));
        Assert.That(activity.SportType.Raw, Is.EqualTo("TrailRun"));
        Assert.That(activity.SportType.IsKnown, Is.True);
    }

    [Test]
    public void DeserializeSummaryActivity_WithUnknownSportType_DoesNotThrow()
    {
        const string json = """
            {
              "id": 1,
              "type": "Run",
              "sport_type": "FutureSport"
            }
            """;

        var activity = JsonSerializer.Deserialize<SummaryActivity>(json, JsonOptions);

        Assert.That(activity, Is.Not.Null);
        Assert.That(activity!.SportType.Known, Is.EqualTo(ActivityType.Unknown));
        Assert.That(activity.SportType.Raw, Is.EqualTo("FutureSport"));
        Assert.That(activity.SportType.IsKnown, Is.False);
    }

    [Test]
    public void DeserializeSummaryActivity_WithNewDocumentedSportType_ParsesSportType()
    {
        const string json = """
            {
              "id": 1,
              "type": "Ride",
              "sport_type": "GravelRide"
            }
            """;

        var activity = JsonSerializer.Deserialize<SummaryActivity>(json, JsonOptions);

        Assert.That(activity, Is.Not.Null);
        Assert.That(activity!.SportType.Known, Is.EqualTo(ActivityType.GravelRide));
        Assert.That(activity.SportType.IsKnown, Is.True);
    }

    [Test]
    public void DeserializeSummaryActivity_WithUnknownTypeField_DoesNotThrow()
    {
        const string json = """
            {
              "id": 1,
              "type": "FutureSport",
              "sport_type": "Run"
            }
            """;

        var activity = JsonSerializer.Deserialize<SummaryActivity>(json, JsonOptions);

        Assert.That(activity, Is.Not.Null);
        Assert.That(activity!.Type, Is.EqualTo(ActivityType.Unknown));
        Assert.That(activity.SportType.Known, Is.EqualTo(ActivityType.Run));
    }

    [Test]
    public void DeserializeSummaryActivity_WithDocumentedSummaryFields_ParsesValues()
    {
        const string json = """
            {
              "id": 1,
              "type": "Run",
              "sport_type": "Run",
              "device_name": "Garmin Forerunner",
              "visibility": "everyone",
              "hide_from_home": false,
              "upload_id_str": "12345",
              "has_heartrate": true,
              "average_heartrate": 145.5,
              "max_heartrate": 172,
              "pr_count": 2,
              "suffer_score": 42
            }
            """;

        var activity = JsonSerializer.Deserialize<SummaryActivity>(json, JsonOptions);

        Assert.That(activity, Is.Not.Null);
        Assert.That(activity!.DeviceName, Is.EqualTo("Garmin Forerunner"));
        Assert.That(activity.Visibility, Is.EqualTo("everyone"));
        Assert.That(activity.UploadIdStr, Is.EqualTo("12345"));
        Assert.That(activity.HasHeartrate, Is.True);
        Assert.That(activity.AverageHeartRate, Is.EqualTo(145.5m));
        Assert.That(activity.MaxHeartRate, Is.EqualTo(172m));
        Assert.That(activity.PrCount, Is.EqualTo(2));
        Assert.That(activity.SufferScore, Is.EqualTo(42m));
    }

    [Test]
    public void DeserializeSummaryActivity_WithFloatingPointSufferScore_ParsesValue()
    {
        const string json = """
            {
              "id": 1,
              "type": "Run",
              "sport_type": "Run",
              "suffer_score": 87.4
            }
            """;

        var activity = JsonSerializer.Deserialize<SummaryActivity>(json, JsonOptions);

        Assert.That(activity, Is.Not.Null);
        Assert.That(activity!.SufferScore, Is.EqualTo(87.4m));
    }

    [Test]
    public void DeserializeDataStream_WithLowercaseResolution_ParsesResolution()
    {
        const string json = """
            {
              "original_size": 100,
              "resolution": "high",
              "series_type": "distance",
              "data": [1, 2, 3]
            }
            """;

        var stream = JsonSerializer.Deserialize<AltitudeStream>(json, JsonOptions);

        Assert.That(stream, Is.Not.Null);
        Assert.That(stream!.Resolution, Is.EqualTo(StreamResolution.High));
        Assert.That(stream.SeriesType, Is.EqualTo(StreamSeriesType.Distance));
    }
}
