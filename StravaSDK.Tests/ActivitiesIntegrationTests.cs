namespace StravaSDK.Tests.Integration;

[TestFixture]
public class ActivitiesIntegrationTests : IntegrationTestBase
{
    [Test]
    public async Task ShouldListActivities()
    {
        var client = GetClient();
        
        var activities = await client.Activities.ListActivitiesAsync();
        
        Assert.That(activities, Is.Not.Null);
        Assert.That(activities.Count, Is.GreaterThan(0));
    }
}