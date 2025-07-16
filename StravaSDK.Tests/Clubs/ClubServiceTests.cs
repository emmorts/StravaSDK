using Moq;
using StravaSDK.Clubs;
using StravaSDK.Clubs.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.Athletes.Models;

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
        public async Task GetClubMembersAsync_WithPagination_CallsCorrectUrl()
        {
            const long clubId = 12345;
            const int page = 2;
            const int perPage = 10;
            var expectedUrl = $"clubs/{clubId}/members?page={page}&per_page={perPage}";
            _mockHttpClient.Setup(c => c.GetAsync<List<ClubAthlete>>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync([]);

            await _clubService.GetClubMembersAsync(clubId, page, perPage, CancellationToken.None);

            _mockHttpClient.Verify(c => c.GetAsync<List<ClubAthlete>>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetClubAdminsAsync_WithPagination_CallsCorrectUrl()
        {
            const long clubId = 12345;
            const int page = 3;
            const int perPage = 5;
            var expectedUrl = $"clubs/{clubId}/admins?page={page}&per_page={perPage}";
            _mockHttpClient.Setup(c => c.GetAsync<List<SummaryAthlete>>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync([]);

            await _clubService.GetClubAdminsAsync(clubId, page, perPage, CancellationToken.None);

            _mockHttpClient.Verify(c => c.GetAsync<List<SummaryAthlete>>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetClubActivitiesAsync_WithPagination_CallsCorrectUrl()
        {
            const long clubId = 12345;
            const int page = 1;
            const int perPage = 20;
            var expectedUrl = $"clubs/{clubId}/activities?page={page}&per_page={perPage}";
            _mockHttpClient.Setup(c => c.GetAsync<List<ClubActivity>>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync([]);

            await _clubService.GetClubActivitiesAsync(clubId, page, perPage, CancellationToken.None);

            _mockHttpClient.Verify(c => c.GetAsync<List<ClubActivity>>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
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
