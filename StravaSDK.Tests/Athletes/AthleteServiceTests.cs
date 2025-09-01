using Moq;
using StravaSDK.Athletes;
using StravaSDK.Athletes.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK.Tests.Athletes
{
    [TestFixture]
    public class AthleteServiceTests
    {
        private Mock<IStravaHttpClient> _mockHttpClient;
        private Mock<IStravaConfiguration> _mockConfiguration;
        private IAthleteService _athleteService;

        [SetUp]
        public void Setup()
        {
            _mockHttpClient = new Mock<IStravaHttpClient>();
            _mockConfiguration = new Mock<IStravaConfiguration>();
            _athleteService = new AthleteService(_mockConfiguration.Object, _mockHttpClient.Object);
        }

        [Test]
        public async Task GetAuthenticatedAthlete_CallsCorrectUrl()
        {
            const string expectedUrl = "athlete";
            var detailedAthlete = new DetailedAthlete { Id = 1, FirstName = "John" };
            _mockHttpClient.Setup(c => c.GetAsync<DetailedAthlete>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(detailedAthlete);

            var result = await _athleteService.GetAuthenticatedAthleteAsync(CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(detailedAthlete.Id));
            _mockHttpClient.Verify(c => c.GetAsync<DetailedAthlete>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetAthleteZonesAsync_CallsCorrectUrl()
        {
            const string expectedUrl = "athlete/zones";
            var zones = new Zones { HeartRate = new HeartRateZones() };
            _mockHttpClient.Setup(c => c.GetAsync<Zones>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(zones);

            var result = await _athleteService.GetAthleteZonesAsync(CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            _mockHttpClient.Verify(c => c.GetAsync<Zones>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetAthleteStatsAsync_WithValidId_CallsCorrectUrl()
        {
            const long athleteId = 123;
            var expectedUrl = $"athletes/{athleteId}/stats";
            var stats = new Stats { BiggestRideDistance = 10000 };
            _mockHttpClient.Setup(c => c.GetAsync<Stats>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(stats);

            var result = await _athleteService.GetAthleteStatsAsync(athleteId, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.BiggestRideDistance, Is.EqualTo(stats.BiggestRideDistance));
            _mockHttpClient.Verify(c => c.GetAsync<Stats>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task UpdateAthleteAsync_WithValidRequest_SendsCorrectBody()
        {
            const string expectedUrl = "athlete";
            var request = new UpdateableAthlete { Weight = 75.5m };
            var expectedResponse = new DetailedAthlete { Id = 1, Weight = request.Weight };
            _mockHttpClient.Setup(c => c.PutAsync<UpdateableAthlete, DetailedAthlete>(
                               expectedUrl,
                               It.IsAny<UpdateableAthlete>(),
                               It.IsAny<CancellationToken>()))
                           .ReturnsAsync(expectedResponse);

            var result = await _athleteService.UpdateAthleteAsync(request, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Weight, Is.EqualTo(request.Weight));
            _mockHttpClient.Verify(c => c.PutAsync<UpdateableAthlete, DetailedAthlete>(
                expectedUrl,
                It.Is<UpdateableAthlete>(req => req.Weight == request.Weight),
                It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
