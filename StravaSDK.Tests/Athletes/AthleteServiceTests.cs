using StravaSDK.Athletes.Models;
using StravaSDK.Tests.Integration;

namespace StravaSDK.Tests.Athletes;

[TestFixture]
public class AthleteServiceTests : IntegrationTestBase
{
    [Test]
    public async Task ShouldGetAuthenticatedAthlete()
    {
        var client = GetClient();
        var cancellationToken = GetCancellationToken();
        
        var athlete = await client.Athletes.GetAuthenticatedAthlete(cancellationToken);
        
        Assert.That(athlete, Is.Not.Null);
    }
}