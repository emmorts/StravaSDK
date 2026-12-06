using System.Text.Json;
using StravaSDK.Activities.Models;
using StravaSDK.Routes.Models;
using StravaSDK.Segments.Models;
using StravaSDK.Serialization;

namespace StravaSDK.Tests.Serialization;

public class ApiContractSerializationTests
{
    [Test]
    public void DeserializeSummaryActivity_WithTags_ParsesTagArray()
    {
        const string json = """
            {
              "id": 1,
              "tags": ["WithPet", "Commute"]
            }
            """;

        var activity = JsonSerializer.Deserialize<SummaryActivity>(json, StravaJsonOptions.Default);

        Assert.That(activity, Is.Not.Null);
        Assert.That(activity!.Tags, Is.EqualTo(new[] { "WithPet", "Commute" }));
    }

    [Test]
    public void DeserializeSplit_WithSplitNumber_ParsesValue()
    {
        const string json = """{ "split": 3, "distance": 1000 }""";

        var split = JsonSerializer.Deserialize<Split>(json, StravaJsonOptions.Default);

        Assert.That(split, Is.Not.Null);
        Assert.That(split!.SplitNumber, Is.EqualTo(3));
        Assert.That(split.Distance, Is.EqualTo(1000));
    }

    [Test]
    public void DeserializeRoute_WithWaypointFields_ParsesValues()
    {
        const string json = """
            {
              "id": 1,
              "waypoints": [
                {
                  "latlng": [37.8, -122.4],
                  "target_latlng": [37.9, -122.5],
                  "categories": ["Water", "Food"],
                  "title": "Water stop",
                  "description": "Fountain",
                  "distance_into_route": 1500.5
                }
              ]
            }
            """;

        var route = JsonSerializer.Deserialize<Route>(json, StravaJsonOptions.Default);

        Assert.That(route, Is.Not.Null);
        var waypoint = route!.Waypoints.Single();
        Assert.That(waypoint.LatLng, Is.EqualTo(new[] { 37.8m, -122.4m }));
        Assert.That(waypoint.TargetLatLng, Is.EqualTo(new[] { 37.9m, -122.5m }));
        Assert.That(waypoint.Categories, Is.EqualTo(new[] { "Water", "Food" }));
        Assert.That(waypoint.DistanceIntoRoute, Is.EqualTo(1500.5f));
    }

    [Test]
    public void DeserializeSummarySegment_WithPerformanceEfforts_UsesCorrectTypes()
    {
        const string json = """
            {
              "id": 1,
              "athlete_pr_effort": {
                "pr_activity_id": 2,
                "pr_elapsed_time": 300,
                "pr_date": "2020-01-02T03:04:05Z",
                "effort_count": 5
              },
              "athlete_segment_stats": {
                "id": 3,
                "activity_id": 4,
                "elapsed_time": 301,
                "distance": 1000,
                "start_date": "2020-01-02T03:04:05Z"
              }
            }
            """;

        var segment = JsonSerializer.Deserialize<SummarySegment>(json, StravaJsonOptions.Default);

        Assert.That(segment, Is.Not.Null);
        Assert.That(segment!.AthletePrEffort.PrElapsedTime, Is.EqualTo(300));
        Assert.That(segment.AthletePrEffort.EffortCount, Is.EqualTo(5));
        Assert.That(segment.AthleteSegmentStats.ElapsedTime, Is.EqualTo(301));
        Assert.That(segment.AthleteSegmentStats.Distance, Is.EqualTo(1000));
    }

    [Test]
    public void DeserializeActivityTotal_WithAchievementCount_ParsesValue()
    {
        const string json = """{ "achievement_count": 7 }""";

        var total = JsonSerializer.Deserialize<ActivityTotal>(json, StravaJsonOptions.Default);

        Assert.That(total, Is.Not.Null);
        Assert.That(total!.AchievementCount, Is.EqualTo(7));
    }

    [Test]
    public void SerializeUpdatableActivity_WithTagsAndVisibility_UsesDocumentedJsonShape()
    {
        var activity = new UpdatableActivity
        {
            Visibility = "only_me",
            Tags = new ActivityTags { WithPet = true, Recovery = false }
        };

        var json = JsonSerializer.Serialize(activity, StravaJsonOptions.Default);

        Assert.That(json, Does.Contain("\"visibility\":\"only_me\""));
        Assert.That(json, Does.Contain("\"tags\""));
        Assert.That(json, Does.Contain("\"WithPet\":true"));
        Assert.That(json, Does.Contain("\"Recovery\":false"));
        Assert.That(json, Does.Not.Contain("\"Competition\""));
    }
}
