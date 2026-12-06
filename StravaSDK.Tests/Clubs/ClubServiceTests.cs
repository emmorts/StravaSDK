using Moq;
using StravaSDK.Clubs;
using StravaSDK.Clubs.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK.Tests.Clubs
{
    [TestFixture]
    public class ClubServiceTests
    {
        private Mock<IStravaHttpClient> _mockHttpClient;
        private Mock<IStravaConfiguration> _mockConfiguration;
        private IClubService _clubService;

        [SetUp]
        public void Setup()
        {
            _mockHttpClient = new Mock<IStravaHttpClient>();
            _mockConfiguration = new Mock<IStravaConfiguration>();
            _clubService = new ClubService(_mockConfiguration.Object, _mockHttpClient.Object);
        }

        [Test]
        public async Task GetClubAsync_WithValidId_CallsCorrectUrl()
        {
            const long clubId = 12345;
            var expectedUrl = $"clubs/{clubId}";
            var detailedClub = new DetailedClub { Id = clubId, Name = "Test Club" };
            _mockHttpClient.Setup(c => c.GetAsync<DetailedClub>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(detailedClub);

            var result = await _clubService.GetClubAsync(clubId, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(clubId));
            _mockHttpClient.Verify(c => c.GetAsync<DetailedClub>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetAthleteClubsAsync_WithPagination_CallsCorrectUrl()
        {
            const int page = 4;
            const int perPage = 25;
            var expectedUrl = $"athlete/clubs?page={page}&per_page={perPage}";
            _mockHttpClient.Setup(c => c.GetAsync<List<SummaryClub>>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync([]);

            await _clubService.GetAthleteClubsAsync(page, perPage, CancellationToken.None);

            _mockHttpClient.Verify(c => c.GetAsync<List<SummaryClub>>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
