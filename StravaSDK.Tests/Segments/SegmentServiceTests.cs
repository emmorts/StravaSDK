using Moq;
using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Common;
using StravaSDK.Segments;
using StravaSDK.Segments.Models;

namespace StravaSDK.Tests.Segments;

[TestFixture]
public class SegmentServiceTests
{
    private Mock<IStravaHttpClient> _mockHttpClient;
    private ISegmentService _segmentService;

    [SetUp]
    public void Setup()
    {
        _mockHttpClient = new Mock<IStravaHttpClient>();
        _segmentService = new SegmentService(_mockHttpClient.Object);
    }

    [Test]
    public async Task GetAsync_WithValidId_CallsCorrectUrl()
    {
        const long segmentId = 123456;
        var expectedUrl = $"segments/{segmentId}";
        var segment = new DetailedSegment { Id = segmentId, Name = "Test Segment" };
        _mockHttpClient.Setup(c => c.GetAsync<DetailedSegment>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(segment);

        var result = await _segmentService.GetAsync(segmentId);

        Assert.That(result.Id, Is.EqualTo(segmentId));
        _mockHttpClient.Verify(c => c.GetAsync<DetailedSegment>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetStreamsAsync_WithValidKeys_CallsCorrectUrl()
    {
        const long segmentId = 654321;
        var keys = new[] { StreamType.Latlng, StreamType.Distance };
        var expectedUrl = $"segments/{segmentId}/streams?keys=latlng,distance&key_by_type=true";
        _mockHttpClient.Setup(c => c.GetAsync<ActivityStreams>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(new ActivityStreams());

        await _segmentService.GetStreamsAsync(segmentId, keys);

        _mockHttpClient.Verify(c => c.GetAsync<ActivityStreams>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public void GetStreamsAsync_WithInvalidKeys_ThrowsArgumentException()
    {
        const long segmentId = 654321;
        var keys = new[] { StreamType.Heartrate };

        Assert.ThrowsAsync<ArgumentException>(() => _segmentService.GetStreamsAsync(segmentId, keys));
    }

    [Test]
    public async Task ExploreAsync_WithCoordinatesAndFilters_CallsCorrectUrl()
    {
        var southWest = new Coordinates(37.821362m, -122.505373m);
        var northEast = new Coordinates(37.842038m, -122.465977m);
        const string activityType = "riding";
        const int minCat = 1;
        const int maxCat = 5;
        const string expectedUrl = "segments/explore?bounds=37.821362,-122.505373,37.842038,-122.465977&activity_type=riding&min_cat=1&max_cat=5";
        _mockHttpClient.Setup(c => c.GetAsync<ExploreSegmentsResponse>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(new ExploreSegmentsResponse());

        await _segmentService.ExploreAsync(southWest, northEast, activityType, minCat, maxCat);

        _mockHttpClient.Verify(c => c.GetAsync<ExploreSegmentsResponse>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task ExploreAsync_WithRequestObject_CallsCorrectUrl()
    {
        var request = new ExploreSegmentsRequest
        {
            SouthWest = new Coordinates(37.821362m, -122.505373m),
            NorthEast = new Coordinates(37.842038m, -122.465977m),
            ActivityType = "running"
        };
        const string expectedUrl = "segments/explore?bounds=37.821362,-122.505373,37.842038,-122.465977&activity_type=running";
        _mockHttpClient.Setup(c => c.GetAsync<ExploreSegmentsResponse>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(new ExploreSegmentsResponse());

        await _segmentService.ExploreAsync(request);

        _mockHttpClient.Verify(c => c.GetAsync<ExploreSegmentsResponse>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public void ExploreAsync_WithInvalidCoordinates_ThrowsArgumentOutOfRangeException()
    {
        Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _segmentService.ExploreAsync(new Coordinates(95m, 0m), new Coordinates(10m, 10m)));
        Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _segmentService.ExploreAsync(new Coordinates(0m, 0m), new Coordinates(10m, 190m)));
    }

    [Test]
    public async Task ListStarredAsync_WithPagination_CallsCorrectUrl()
    {
        const int page = 2;
        const int perPage = 10;
        var expectedUrl = $"segments/starred?page={page}&per_page={perPage}";
        _mockHttpClient.Setup(c => c.GetAsync<List<SummarySegment>>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync([]);

        var result = await _segmentService.ListStarredAsync(page, perPage);

        Assert.That(result, Is.Empty);
        _mockHttpClient.Verify(c => c.GetAsync<List<SummarySegment>>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task StarAsync_WhenStarring_SendsFormBodyAndUrl()
    {
        const long segmentId = 98765;
        const bool starred = true;
        var expectedUrl = $"segments/{segmentId}/starred";
        var response = new StarSegmentResponse { Starred = starred };
        string? formBody = null;

        _mockHttpClient.Setup(c => c.PutAsync<StarSegmentResponse>(
                           expectedUrl,
                           It.IsAny<HttpContent>(),
                           It.IsAny<CancellationToken>()))
                       .Callback<string, HttpContent, CancellationToken>((_, content, _) =>
                           formBody = content.ReadAsStringAsync().GetAwaiter().GetResult())
                       .ReturnsAsync(response);

        var result = await _segmentService.StarAsync(segmentId, starred);

        Assert.That(result.Starred, Is.EqualTo(starred));
        Assert.That(formBody, Is.EqualTo("starred=true"));
        _mockHttpClient.Verify(c => c.PutAsync<StarSegmentResponse>(
            expectedUrl,
            It.IsAny<HttpContent>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
