using Moq;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.Gear;
using StravaSDK.Gear.Models;

namespace StravaSDK.Tests.Gear;

[TestFixture]
public class GearServiceTests
{
    private Mock<IStravaHttpClient> _mockHttpClient;
    private IGearService _gearService;

    [SetUp]
    public void Setup()
    {
        _mockHttpClient = new Mock<IStravaHttpClient>();
        _gearService = new GearService(Mock.Of<IStravaConfiguration>(), _mockHttpClient.Object);
    }

    [Test]
    public async Task GetGearAsync_WithValidId_CallsCorrectUrl()
    {
        const string gearId = "b123456";
        var expectedUrl = $"gear/{gearId}";
        var gear = new DetailedGear { Id = gearId, Name = "Road Bike", BrandName = "BMC" };
        _mockHttpClient.Setup(c => c.GetAsync<DetailedGear>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(gear);

        var result = await _gearService.GetGearAsync(gearId, CancellationToken.None);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(gearId));
        Assert.That(result.BrandName, Is.EqualTo("BMC"));
        _mockHttpClient.Verify(c => c.GetAsync<DetailedGear>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public void GetGearAsync_WithEmptyId_ThrowsArgumentException()
    {
        Assert.ThrowsAsync<ArgumentException>(() =>
            _gearService.GetGearAsync(" ", CancellationToken.None));
    }
}
