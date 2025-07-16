using Moq;
using StravaSDK.Routes;
using StravaSDK.Routes.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.Activities.Models;

namespace StravaSDK.Tests.Routes
{
    [TestFixture]
    public class RouteServiceTests
    {
        private Mock<IStravaHttpClient> _mockHttpClient;
        private Mock<IStravaConfiguration> _mockConfiguration;
        private IRouteService _routeService;

        [SetUp]
        public void Setup()
        {
            _mockHttpClient = new Mock<IStravaHttpClient>();
            _mockConfiguration = new Mock<IStravaConfiguration>();
            _routeService = new RouteService(_mockConfiguration.Object, _mockHttpClient.Object);
        }

        [Test]
        public async Task GetRouteByIdAsync_WithValidId_CallsCorrectUrl()
        {
            const long routeId = 123;
            var expectedUrl = $"routes/{routeId}";
            var route = new Route { Id = routeId, Name = "My Favorite Route" };
            _mockHttpClient.Setup(c => c.GetAsync<Route>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(route);

            var result = await _routeService.GetRouteByIdAsync(routeId, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(routeId));
            _mockHttpClient.Verify(c => c.GetAsync<Route>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetRoutesByAthleteIdAsync_WithPagination_CallsCorrectUrl()
        {
            const long athleteId = 456;
            const int page = 2;
            const int perPage = 15;
            var expectedUrl = $"athletes/{athleteId}/routes?page={page}&per_page={perPage}";
            _mockHttpClient.Setup(c => c.GetAsync<Route[]>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync([]);

            await _routeService.GetRoutesByAthleteIdAsync(athleteId, page, perPage, CancellationToken.None);

            _mockHttpClient.Verify(c => c.GetAsync<Route[]>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task ExportRouteAsGpxAsync_WithValidId_CallsCorrectUrl()
        {
            const long routeId = 789;
            var expectedUrl = $"routes/{routeId}/export_gpx";
            var gpxContent = "<gpx></gpx>";
            _mockHttpClient.Setup(c => c.GetAsync<string>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(gpxContent);

            var result = await _routeService.ExportRouteAsGpxAsync(routeId, CancellationToken.None);

            Assert.That(result, Is.EqualTo(gpxContent));
            _mockHttpClient.Verify(c => c.GetAsync<string>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task ExportRouteAsGpxStreamAsync_WithValidId_CallsCorrectUrl()
        {
            const long routeId = 789;
            var expectedUrl = $"routes/{routeId}/export_gpx";
            var stream = new MemoryStream();
            _mockHttpClient.Setup(c => c.GetStreamAsync(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(stream);

            var result = await _routeService.ExportRouteAsGpxStreamAsync(routeId, CancellationToken.None);

            Assert.That(result, Is.EqualTo(stream));
            _mockHttpClient.Verify(c => c.GetStreamAsync(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }
        
        [Test]
        public async Task ExportRouteAsTcxAsync_WithValidId_CallsCorrectUrl()
        {
            const long routeId = 789;
            var expectedUrl = $"routes/{routeId}/export_tcx";
            var tcxContent = "<tcx></tcx>";
            _mockHttpClient.Setup(c => c.GetAsync<string>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(tcxContent);

            var result = await _routeService.ExportRouteAsTcxAsync(routeId, CancellationToken.None);

            Assert.That(result, Is.EqualTo(tcxContent));
            _mockHttpClient.Verify(c => c.GetAsync<string>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task ExportRouteAsTcxStreamAsync_WithValidId_CallsCorrectUrl()
        {
            const long routeId = 789;
            var expectedUrl = $"routes/{routeId}/export_tcx";
            var stream = new MemoryStream();
            _mockHttpClient.Setup(c => c.GetStreamAsync(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(stream);

            var result = await _routeService.ExportRouteAsTcxStreamAsync(routeId, CancellationToken.None);

            Assert.That(result, Is.EqualTo(stream));
            _mockHttpClient.Verify(c => c.GetStreamAsync(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetRouteStreamsAsync_WithValidId_CallsCorrectUrl()
        {
            const long routeId = 101;
            var expectedUrl = $"routes/{routeId}/streams";
            var streams = new ActivityStreams();
            _mockHttpClient.Setup(c => c.GetAsync<ActivityStreams>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(streams);

            var result = await _routeService.GetRouteStreamsAsync(routeId, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            _mockHttpClient.Verify(c => c.GetAsync<ActivityStreams>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
