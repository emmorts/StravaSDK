using Moq;
using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Segments;
using StravaSDK.Segments.Models;

namespace StravaSDK.Tests.Segments;

[TestFixture]
public class SegmentEffortServiceTests
{
    private Mock<IStravaHttpClient> _mockHttpClient;
    private ISegmentEffortService _segmentEffortService;

    [SetUp]
    public void Setup()
    {
        _mockHttpClient = new Mock<IStravaHttpClient>();
        _segmentEffortService = new SegmentEffortService(_mockHttpClient.Object);
    }

    [Test]
    public async Task ListAsync_WithAllParameters_BuildsCorrectUrl()
    {
        const long segmentId = 12345;
        var startDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var endDate = new DateTime(2023, 1, 31, 23, 59, 59, DateTimeKind.Utc);
        const int perPage = 50;
        var expectedUrl = $"segment_efforts?segment_id={segmentId}&per_page={perPage}&start_date_local={startDate:yyyy-MM-ddTHH:mm:ssZ}&end_date_local={endDate:yyyy-MM-ddTHH:mm:ssZ}";

        _mockHttpClient
            .Setup(c => c.GetAsync<List<DetailedSegmentEffort>>(expectedUrl, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var result = await _segmentEffortService.ListAsync(segmentId, startDate, endDate, perPage);

        Assert.That(result, Is.Empty);
        _mockHttpClient.Verify(c => c.GetAsync<List<DetailedSegmentEffort>>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetAsync_WithValidId_BuildsCorrectUrl()
    {
        const long effortId = 67890;
        var expectedUrl = $"segment_efforts/{effortId}";
        var effort = new DetailedSegmentEffort { Id = effortId, Name = "My Best Effort" };

        _mockHttpClient
            .Setup(c => c.GetAsync<DetailedSegmentEffort>(expectedUrl, It.IsAny<CancellationToken>()))
            .ReturnsAsync(effort);

        var result = await _segmentEffortService.GetAsync(effortId);

        Assert.That(result.Id, Is.EqualTo(effortId));
        _mockHttpClient.Verify(c => c.GetAsync<DetailedSegmentEffort>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetStreamsAsync_WithValidKeys_BuildsCorrectUrl()
    {
        const long effortId = 98765;
        var keys = new[] { StreamType.Heartrate, StreamType.Watts };
        var expectedUrl = $"segment_efforts/{effortId}/streams?keys=heartrate,watts&key_by_type=true";

        _mockHttpClient
            .Setup(c => c.GetAsync<ActivityStreams>(expectedUrl, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ActivityStreams());

        await _segmentEffortService.GetStreamsAsync(effortId, keys);

        _mockHttpClient.Verify(c => c.GetAsync<ActivityStreams>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public void GetStreamsAsync_WithNoKeys_ThrowsArgumentException()
    {
        const long effortId = 112233;
        var emptyKeys = Array.Empty<StreamType>();

        Assert.ThrowsAsync<ArgumentException>(() => _segmentEffortService.GetStreamsAsync(effortId, emptyKeys));
    }
}
