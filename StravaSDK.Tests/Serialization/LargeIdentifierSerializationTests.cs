using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;
using StravaSDK.Clubs.Models;
using StravaSDK.Serialization;

namespace StravaSDK.Tests.Serialization;

public class LargeIdentifierSerializationTests
{
    [Test]
    public void DeserializeSummaryActivity_WithIdBeyondJavaScriptSafeInteger_PreservesExactValueAndIdStr()
    {
        const string json = """
            {
              "id": 9007199254740993,
              "id_str": "9007199254740993"
            }
            """;

        var activity = JsonSerializer.Deserialize<SummaryActivity>(json, StravaJsonOptions.Default);

        Assert.That(activity, Is.Not.Null);
        Assert.That(activity!.Id, Is.EqualTo(9007199254740993L));
        Assert.That(activity.IdStr, Is.EqualTo("9007199254740993"));
    }

    [Test]
    public void DeserializeSummaryActivity_WithIdAsJsonString_ParsesValue()
    {
        const string json = """
            {
              "id": "9007199254740993",
              "id_str": "9007199254740993"
            }
            """;

        var activity = JsonSerializer.Deserialize<SummaryActivity>(json, StravaJsonOptions.Default);

        Assert.That(activity, Is.Not.Null);
        Assert.That(activity!.Id, Is.EqualTo(9007199254740993L));
        Assert.That(activity.IdStr, Is.EqualTo("9007199254740993"));
    }

    [Test]
    public void DeserializeDetailedActivity_WithIdStr_ParsesValue()
    {
        const string json = """
            {
              "id": 18446744073709551615,
              "id_str": "18446744073709551615"
            }
            """;

        var activity = ResilientJsonDeserializer.Deserialize<DetailedActivity>(
            json,
            StravaJsonOptions.Default,
            NullLogger.Instance);

        Assert.That(activity, Is.Not.Null);
        Assert.That(activity!.IdStr, Is.EqualTo("18446744073709551615"));
    }

    [Test]
    public void DeserializeDetailedAthlete_WithIdStr_ParsesValue()
    {
        const string json = """
            {
              "id": 9007199254740993,
              "id_str": "9007199254740993",
              "firstname": "Jane"
            }
            """;

        var athlete = JsonSerializer.Deserialize<DetailedAthlete>(json, StravaJsonOptions.Default);

        Assert.That(athlete, Is.Not.Null);
        Assert.That(athlete!.Id, Is.EqualTo(9007199254740993L));
        Assert.That(athlete.IdStr, Is.EqualTo("9007199254740993"));
    }

    [Test]
    public void DeserializeClubActivityAndClubAthlete_WithIdStr_ParsesValue()
    {
        const string clubActivityJson = """
            {
              "id": 9007199254740993,
              "id_str": "9007199254740993",
              "athlete": { "id": 123, "id_str": "123" }
            }
            """;
        const string clubAthleteJson = """
            {
              "id": 9007199254740993,
              "id_str": "9007199254740993"
            }
            """;

        var clubActivity = JsonSerializer.Deserialize<ClubActivity>(clubActivityJson, StravaJsonOptions.Default);
        var clubAthlete = JsonSerializer.Deserialize<ClubAthlete>(clubAthleteJson, StravaJsonOptions.Default);

        Assert.That(clubActivity, Is.Not.Null);
        Assert.That(clubActivity!.IdStr, Is.EqualTo("9007199254740993"));
        Assert.That(clubActivity.Athlete.IdStr, Is.EqualTo("123"));

        Assert.That(clubAthlete, Is.Not.Null);
        Assert.That(clubAthlete!.Id, Is.EqualTo(9007199254740993L));
        Assert.That(clubAthlete.IdStr, Is.EqualTo("9007199254740993"));
    }

    [Test]
    public void DeserializeLap_WithNestedMetaActivityAndAthleteIdStr_ParsesValues()
    {
        const string json = """
            {
              "id": 1,
              "activity": { "id": 9007199254740993, "id_str": "9007199254740993" },
              "athlete": { "id": 9007199254740994, "id_str": "9007199254740994" }
            }
            """;

        var lap = JsonSerializer.Deserialize<Lap>(json, StravaJsonOptions.Default);

        Assert.That(lap, Is.Not.Null);
        Assert.That(lap!.Activity, Is.Not.Null);
        Assert.That(lap.Activity!.IdStr, Is.EqualTo("9007199254740993"));
        Assert.That(lap.Athlete, Is.Not.Null);
        Assert.That(lap.Athlete!.IdStr, Is.EqualTo("9007199254740994"));
    }

    [Test]
    public void DeserializeSummaryActivity_WhenIdExceedsInt64_KeepsIdStr()
    {
        const string json = """
            {
              "id": 18446744073709551615,
              "id_str": "18446744073709551615"
            }
            """;

        var activity = ResilientJsonDeserializer.Deserialize<SummaryActivity>(
            json,
            StravaJsonOptions.Default,
            NullLogger.Instance);

        Assert.That(activity, Is.Not.Null);
        Assert.That(activity!.IdStr, Is.EqualTo("18446744073709551615"));
    }
}
