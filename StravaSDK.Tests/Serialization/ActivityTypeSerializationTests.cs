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
}
