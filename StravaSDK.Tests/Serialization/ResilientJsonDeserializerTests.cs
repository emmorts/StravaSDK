using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using StravaSDK.Activities.Models;
using StravaSDK.Serialization;

namespace StravaSDK.Tests.Serialization;

public class ResilientJsonDeserializerTests
{
    [Test]
    public void Deserialize_WithInvalidPropertyValue_RecoversAndReturnsRemainingData()
    {
        const string json = """
            [
              {
                "id": 1,
                "type": "Run",
                "sport_type": "Run",
                "name": "Broken activity",
                "suffer_score": "not-a-number"
              },
              {
                "id": 2,
                "type": "Ride",
                "sport_type": "Ride",
                "name": "Good activity",
                "suffer_score": 50
              }
            ]
            """;

        var activities = ResilientJsonDeserializer.Deserialize<IList<SummaryActivity>>(
            json,
            StravaJsonOptions.Default,
            NullLogger.Instance);

        Assert.That(activities, Is.Not.Null);
        Assert.That(activities!, Has.Count.EqualTo(2));
        Assert.That(activities[0].Id, Is.EqualTo(1));
        Assert.That(activities[0].Name, Is.EqualTo("Broken activity"));
        Assert.That(activities[0].SufferScore, Is.Null);
        Assert.That(activities[1].SufferScore, Is.EqualTo(50m));
    }

    [Test]
    public void Deserialize_WithMultipleInvalidProperties_RecoversAll()
    {
        const string json = """
            {
              "id": 1,
              "type": "Run",
              "sport_type": "Run",
              "suffer_score": "bad",
              "average_heartrate": "also-bad",
              "distance": 5000
            }
            """;

        var activity = ResilientJsonDeserializer.Deserialize<SummaryActivity>(
            json,
            StravaJsonOptions.Default,
            NullLogger.Instance);

        Assert.That(activity, Is.Not.Null);
        Assert.That(activity!.Id, Is.EqualTo(1));
        Assert.That(activity.Distance, Is.EqualTo(5000));
        Assert.That(activity.SufferScore, Is.Null);
        Assert.That(activity.AverageHeartRate, Is.Null);
    }

    [Test]
    public void Deserialize_WhenJsonIsMalformed_ThrowsJsonException()
    {
        Assert.Throws<JsonException>(() =>
            ResilientJsonDeserializer.Deserialize<SummaryActivity>(
                "{not json",
                StravaJsonOptions.Default,
                NullLogger.Instance));
    }

    [Test]
    public void Deserialize_WhenInvalidIdValue_StripsFieldAndReturnsRemainingData()
    {
        const string json = """{"id": "not-a-number", "type": "Run", "sport_type": "Run", "name": "Still usable"}""";

        var activity = ResilientJsonDeserializer.Deserialize<SummaryActivity>(
            json,
            StravaJsonOptions.Default,
            NullLogger.Instance);

        Assert.That(activity, Is.Not.Null);
        Assert.That(activity!.Id, Is.EqualTo(0));
        Assert.That(activity.Name, Is.EqualTo("Still usable"));
        Assert.That(activity.Type, Is.EqualTo(ActivityType.Run));
    }

    [Test]
    public void Deserialize_WhenRecoveryIsImpossible_ThrowsWithPathAndValue()
    {
        const string json = """[{"id": 1, "type": "Run", "sport_type": "Run"}]""";

        var ex = Assert.Throws<JsonException>(() =>
            ResilientJsonDeserializer.Deserialize<SummaryActivity>(
                json,
                StravaJsonOptions.Default,
                NullLogger.Instance));

        Assert.That(ex!.Message, Does.Contain(nameof(SummaryActivity)));
    }

    [Test]
    public void Deserialize_Utf8Span_WithValidAndInvalidProperties_RecoversCleanly()
    {
        ReadOnlySpan<byte> validUtf8 = """{"id":42,"type":"Run","sport_type":"Run","name":"Fast Path"}"""u8;
        var fast = ResilientJsonDeserializer.Deserialize<SummaryActivity>(
            validUtf8,
            StravaJsonOptions.Default,
            NullLogger.Instance);

        Assert.That(fast, Is.Not.Null);
        Assert.That(fast!.Id, Is.EqualTo(42));
        Assert.That(fast.Name, Is.EqualTo("Fast Path"));

        ReadOnlySpan<byte> invalidUtf8 = """{"id":43,"type":"Run","sport_type":"Run","suffer_score":"bad","name":"Recovered"}"""u8;
        var recovered = ResilientJsonDeserializer.Deserialize<SummaryActivity>(
            invalidUtf8,
            StravaJsonOptions.Default,
            NullLogger.Instance);

        Assert.That(recovered, Is.Not.Null);
        Assert.That(recovered!.Id, Is.EqualTo(43));
        Assert.That(recovered.Name, Is.EqualTo("Recovered"));
        Assert.That(recovered.SufferScore, Is.Null);
    }
}
