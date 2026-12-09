using Moq;
using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Routes;
using StravaSDK.Routes.Models;

namespace StravaSDK.Tests.Routes;

[TestFixture]
public class RouteServiceTests
{
    private Mock<IStravaHttpClient> _mockHttpClient;
    private IRouteService _routeService;

    [SetUp]
    public void Setup()
    {
        _mockHttpClient = new Mock<IStravaHttpClient>();
        _routeService = new RouteService(_mockHttpClient.Object);
    }

    [Test]
    public async Task GetAsync_WithValidId_CallsCorrectUrl()
    {
        const long routeId = 123;
        var expectedUrl = $"routes/{routeId}";
        var route = new Route { Id = routeId, Name = "My Favorite Route" };
        _mockHttpClient.Setup(c => c.GetAsync<Route>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(route);

        var result = await _routeService.GetAsync(routeId);

        Assert.That(result.Id, Is.EqualTo(routeId));
        _mockHttpClient.Verify(c => c.GetAsync<Route>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task ListForAthleteAsync_WithPagination_CallsCorrectUrl()
    {
        const long athleteId = 456;
        const int page = 2;
        const int perPage = 15;
        var expectedUrl = $"athletes/{athleteId}/routes?page={page}&per_page={perPage}";
        _mockHttpClient.Setup(c => c.GetAsync<List<Route>>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync([]);

        var result = await _routeService.ListForAthleteAsync(athleteId, page, perPage);

        Assert.That(result, Is.Empty);
        _mockHttpClient.Verify(c => c.GetAsync<List<Route>>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task ExportGpxAsync_WithValidId_CallsGetStringAsync()
    {
        const long routeId = 789;
        var expectedUrl = $"routes/{routeId}/export_gpx";
        const string gpxContent = "<gpx></gpx>";
        _mockHttpClient.Setup(c => c.GetStringAsync(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(gpxContent);

        var result = await _routeService.ExportGpxAsync(routeId);

        Assert.That(result, Is.EqualTo(gpxContent));
        _mockHttpClient.Verify(c => c.GetStringAsync(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task ExportGpxStreamAsync_WithValidId_CallsCorrectUrl()
    {
        const long routeId = 789;
        var expectedUrl = $"routes/{routeId}/export_gpx";
        var stream = new MemoryStream();
        _mockHttpClient.Setup(c => c.GetStreamAsync(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(stream);

        var result = await _routeService.ExportGpxStreamAsync(routeId);

        Assert.That(result, Is.EqualTo(stream));
        _mockHttpClient.Verify(c => c.GetStreamAsync(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task ExportTcxAsync_WithValidId_CallsGetStringAsync()
    {
        const long routeId = 789;
        var expectedUrl = $"routes/{routeId}/export_tcx";
        const string tcxContent = "<tcx></tcx>";
        _mockHttpClient.Setup(c => c.GetStringAsync(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(tcxContent);

        var result = await _routeService.ExportTcxAsync(routeId);

        Assert.That(result, Is.EqualTo(tcxContent));
        _mockHttpClient.Verify(c => c.GetStringAsync(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task ExportTcxStreamAsync_WithValidId_CallsCorrectUrl()
    {
        const long routeId = 789;
        var expectedUrl = $"routes/{routeId}/export_tcx";
        var stream = new MemoryStream();
        _mockHttpClient.Setup(c => c.GetStreamAsync(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(stream);

        var result = await _routeService.ExportTcxStreamAsync(routeId);

        Assert.That(result, Is.EqualTo(stream));
        _mockHttpClient.Verify(c => c.GetStreamAsync(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetStreamsAsync_WithValidId_CallsCorrectUrl()
    {
        const long routeId = 101;
        var expectedUrl = $"routes/{routeId}/streams";
        var streams = new ActivityStreams();
        _mockHttpClient.Setup(c => c.GetAsync<ActivityStreams>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(streams);

        var result = await _routeService.GetStreamsAsync(routeId);

        Assert.That(result, Is.Not.Null);
        _mockHttpClient.Verify(c => c.GetAsync<ActivityStreams>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }
}
