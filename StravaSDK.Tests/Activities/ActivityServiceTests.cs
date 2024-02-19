using StravaSDK.Activities.Models;

namespace StravaSDK.Tests.Activities;

[TestFixture]
public class ActivityServiceTests : IntegrationTestBase
{
    [Test]
    public async Task ShouldListActivities()
    {
        var client = GetClient();
        
        var activities = await client.Activities.ListActivitiesAsync();
        
        Assert.That(activities, Is.Not.Null);
        Assert.That(activities.Count, Is.GreaterThan(0));
    }
    
    [Test]
    public async Task ShouldGetActivity()
    {
        var client = GetClient();
        
        var activities = await client.Activities.GetActivityAsync(8477784565, false, GetCancellationToken());
        
        Assert.That(activities, Is.Not.Null);
    }
    
    [Test]
    public async Task ShouldGetActivityStream()
    {
        var client = GetClient();
        
        var dataStreams = await client.Activities.GetActivityStreamAsync(10782531921, new List<StreamType>
        {
            StreamType.Latlng,
            StreamType.Time,
            StreamType.Heartrate
        }, GetCancellationToken());
        
        Assert.That(dataStreams, Is.Not.Null);
    }
}