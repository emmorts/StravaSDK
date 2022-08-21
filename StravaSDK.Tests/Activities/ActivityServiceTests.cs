using StravaSDK.Tests.Integration;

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
        
        var activities = await client.Activities.GetActivityAsync(7677623489, false, GetCancellationToken());
        
        Assert.That(activities, Is.Not.Null);
    }
}