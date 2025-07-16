using Moq;
using StravaSDK.Segments;
using StravaSDK.Segments.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.Activities.Models;

namespace StravaSDK.Tests.Segments
{
    [TestFixture]
    public class SegmentEffortServiceTests
    {
        private Mock<IStravaHttpClient> _mockHttpClient;
        private Mock<IStravaConfiguration> _mockConfiguration;
        private ISegmentEffortService _segmentEffortService;

        [SetUp]
        public void Setup()
        {
            _mockHttpClient = new Mock<IStravaHttpClient>();
            _mockConfiguration = new Mock<IStravaConfiguration>();
            _segmentEffortService = new SegmentEffortService(_mockConfiguration.Object, _mockHttpClient.Object);
        }

        [Test]
        public async Task ListSegmentEffortsAsync_WithAllParameters_BuildsCorrectUrl()
        {
            const long segmentId = 12345;
            var startDate = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var endDate = new DateTime(2023, 1, 31, 23, 59, 59, DateTimeKind.Utc);
            const int perPage = 50;
            var expectedUrl = $"segment_efforts?segment_id={segmentId}&per_page={perPage}&start_date_local={startDate:yyyy-MM-ddTHH:mm:ssZ}&end_date_local={endDate:yyyy-MM-ddTHH:mm:ssZ}";

            _mockHttpClient
                .Setup(c => c.GetAsync<List<DetailedSegmentEffort>>(expectedUrl, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<DetailedSegmentEffort>());

            await _segmentEffortService.ListSegmentEffortsAsync(segmentId, startDate, endDate, perPage, CancellationToken.None);

            _mockHttpClient.Verify(c => c.GetAsync<List<DetailedSegmentEffort>>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetSegmentEffortAsync_WithValidId_BuildsCorrectUrl()
        {
            const long effortId = 67890;
            var expectedUrl = $"segment_efforts/{effortId}";
            var effort = new DetailedSegmentEffort { Id = effortId, Name = "My Best Effort" };

            _mockHttpClient
                .Setup(c => c.GetAsync<DetailedSegmentEffort>(expectedUrl, It.IsAny<CancellationToken>()))
                .ReturnsAsync(effort);

            var result = await _segmentEffortService.GetSegmentEffortAsync(effortId, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(effortId));
            _mockHttpClient.Verify(c => c.GetAsync<DetailedSegmentEffort>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task GetSegmentEffortStreamsAsync_WithValidKeys_BuildsCorrectUrl()
        {
            const long effortId = 98765;
            var keys = new[] { StreamType.Heartrate, StreamType.Watts };
            var expectedUrl = $"segment_efforts/{effortId}/streams?keys=heartrate,watts&key_by_type=true";

            _mockHttpClient
                .Setup(c => c.GetAsync<ActivityStreams>(expectedUrl, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new ActivityStreams());

            await _segmentEffortService.GetSegmentEffortStreamsAsync(effortId, keys, CancellationToken.None);

            _mockHttpClient.Verify(c => c.GetAsync<ActivityStreams>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public void GetSegmentEffortStreamsAsync_WithNoKeys_ThrowsArgumentException()
        {
            const long effortId = 112233;
            var emptyKeys = Array.Empty<StreamType>();

            Assert.ThrowsAsync<ArgumentException>(() => _segmentEffortService.GetSegmentEffortStreamsAsync(effortId, emptyKeys, CancellationToken.None));
        }
    }
}
