using Moq;
using StravaSDK.Activities.Models;
using StravaSDK.Athletes;
using StravaSDK.Athletes.Models;
using StravaSDK.Clients;

namespace StravaSDK.Tests.Athletes;

[TestFixture]
public class AthleteServiceTests
{
    private Mock<IStravaHttpClient> _mockHttpClient;
    private IAthleteService _athleteService;

    [SetUp]
    public void Setup()
    {
        _mockHttpClient = new Mock<IStravaHttpClient>();
        _athleteService = new AthleteService(_mockHttpClient.Object);
    }

    [Test]
    public async Task GetAuthenticatedAsync_CallsCorrectUrl()
    {
        const string expectedUrl = "athlete";
        var detailedAthlete = new DetailedAthlete { Id = 1, FirstName = "John" };
        _mockHttpClient.Setup(c => c.GetAsync<DetailedAthlete>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(detailedAthlete);

        var result = await _athleteService.GetAuthenticatedAsync();

        Assert.That(result.Id, Is.EqualTo(detailedAthlete.Id));
        _mockHttpClient.Verify(c => c.GetAsync<DetailedAthlete>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetZonesAsync_CallsCorrectUrl()
    {
        const string expectedUrl = "athlete/zones";
        var zones = new Zones { HeartRate = new HeartRateZones() };
        _mockHttpClient.Setup(c => c.GetAsync<Zones>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(zones);

        var result = await _athleteService.GetZonesAsync();

        Assert.That(result.HeartRate, Is.Not.Null);
        _mockHttpClient.Verify(c => c.GetAsync<Zones>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetStatsAsync_WithValidId_CallsCorrectUrl()
    {
        const long athleteId = 123;
        var expectedUrl = $"athletes/{athleteId}/stats";
        var stats = new ActivityStats { BiggestRideDistance = 10000 };
        _mockHttpClient.Setup(c => c.GetAsync<ActivityStats>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(stats);

        var result = await _athleteService.GetStatsAsync(athleteId);

        Assert.That(result.BiggestRideDistance, Is.EqualTo(stats.BiggestRideDistance));
        _mockHttpClient.Verify(c => c.GetAsync<ActivityStats>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task UpdateAsync_WithValidRequest_SendsMultipartFormBody()
    {
        const string expectedUrl = "athlete";
        var request = new UpdateableAthlete { Weight = 75.5m };
        var expectedResponse = new DetailedAthlete { Id = 1, Weight = request.Weight };
        string? body = null;

        _mockHttpClient.Setup(c => c.PutAsync<DetailedAthlete>(
                           expectedUrl,
                           It.IsAny<HttpContent>(),
                           It.IsAny<CancellationToken>()))
                       .Callback<string, HttpContent, CancellationToken>((_, content, _) =>
                           body = content.ReadAsStringAsync().GetAwaiter().GetResult())
                       .ReturnsAsync(expectedResponse);

        var result = await _athleteService.UpdateAsync(request);

        Assert.That(result.Weight, Is.EqualTo(request.Weight));
        Assert.That(body, Does.Contain("75.5"));
        _mockHttpClient.Verify(c => c.PutAsync<DetailedAthlete>(
            expectedUrl,
            It.IsAny<HttpContent>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task UpdateWeightAsync_WithValidWeight_SendsMultipartFormBody()
    {
        const string expectedUrl = "athlete";
        var expectedResponse = new DetailedAthlete { Id = 1, Weight = 72.0m };
        string? body = null;

        _mockHttpClient.Setup(c => c.PutAsync<DetailedAthlete>(
                           expectedUrl,
                           It.IsAny<HttpContent>(),
                           It.IsAny<CancellationToken>()))
                       .Callback<string, HttpContent, CancellationToken>((_, content, _) =>
                           body = content.ReadAsStringAsync().GetAwaiter().GetResult())
                       .ReturnsAsync(expectedResponse);

        var result = await _athleteService.UpdateWeightAsync(72.0m);

        Assert.That(result.Weight, Is.EqualTo(72.0m));
        Assert.That(body, Does.Contain("72.0"));
    }

    [Test]
    public void UpdateAsync_WithoutWeight_ThrowsArgumentException()
    {
        var request = new UpdateableAthlete();

        Assert.ThrowsAsync<ArgumentException>(() =>
            _athleteService.UpdateAsync(request));
    }
}
