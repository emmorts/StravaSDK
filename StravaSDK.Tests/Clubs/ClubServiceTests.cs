using Moq;
using StravaSDK.Clients;
using StravaSDK.Clubs;
using StravaSDK.Clubs.Models;

namespace StravaSDK.Tests.Clubs;

[TestFixture]
public class ClubServiceTests
{
    private Mock<IStravaHttpClient> _mockHttpClient;
    private IClubService _clubService;

    [SetUp]
    public void Setup()
    {
        _mockHttpClient = new Mock<IStravaHttpClient>();
        _clubService = new ClubService(_mockHttpClient.Object);
    }

    [Test]
    public async Task GetAsync_WithValidId_CallsCorrectUrl()
    {
        const long clubId = 12345;
        var expectedUrl = $"clubs/{clubId}";
        var detailedClub = new DetailedClub { Id = clubId, Name = "Test Club" };
        _mockHttpClient.Setup(c => c.GetAsync<DetailedClub>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(detailedClub);

        var result = await _clubService.GetAsync(clubId);

        Assert.That(result.Id, Is.EqualTo(clubId));
        _mockHttpClient.Verify(c => c.GetAsync<DetailedClub>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task ListAsync_WithPagination_CallsCorrectUrl()
    {
        const int page = 4;
        const int perPage = 25;
        var expectedUrl = $"athlete/clubs?page={page}&per_page={perPage}";
        _mockHttpClient.Setup(c => c.GetAsync<List<SummaryClub>>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync([]);

        var result = await _clubService.ListAsync(page, perPage);

        Assert.That(result, Is.Empty);
        _mockHttpClient.Verify(c => c.GetAsync<List<SummaryClub>>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }
}
