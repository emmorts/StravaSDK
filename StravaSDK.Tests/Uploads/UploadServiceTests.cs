using Moq;
using StravaSDK.Uploads;
using StravaSDK.Uploads.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK.Tests.Uploads
{
    [TestFixture]
    public class UploadServiceTests
    {
        private Mock<IStravaHttpClient> _mockHttpClient;
        private Mock<IStravaConfiguration> _mockConfiguration;
        private IUploadService _uploadService;

        [SetUp]
        public void Setup()
        {
            _mockHttpClient = new Mock<IStravaHttpClient>();
            _mockConfiguration = new Mock<IStravaConfiguration>();
            _uploadService = new UploadService(_mockConfiguration.Object, _mockHttpClient.Object);
        }

        [Test]
        public async Task CreateUploadAsync_WithValidRequest_SendsCorrectContent()
        {
            var request = new CreateUploadRequest
            {
                File = new MemoryStream(),
                FileName = "test.gpx",
                Name = "Test Upload",
                DataType = DataType.Gpx
            };
            var expectedResponse = new Upload { Id = 123, Status = "Your activity is being processed." };

            _mockHttpClient
                .Setup(c => c.PostAsync<Upload>(
                    "uploads",
                    It.IsAny<HttpContent>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(expectedResponse);

            var result = await _uploadService.CreateUploadAsync(request, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(expectedResponse.Id));
            _mockHttpClient.Verify(
                c => c.PostAsync<Upload>(
                    "uploads",
                    It.IsAny<MultipartFormDataContent>(),
                    It.IsAny<CancellationToken>()
                ),
                Times.Once
            );
        }

        [Test]
        public async Task CreateUploadAsync_WithSportType_SendsRequestSuccessfully()
        {
            var request = new CreateUploadRequest
            {
                File = new MemoryStream(),
                FileName = "workout.json",
                Name = "Strength Session",
                DataType = DataType.Json,
                SportType = "WeightTraining"
            };

            _mockHttpClient
                .Setup(c => c.PostAsync<Upload>(
                    "uploads",
                    It.IsAny<HttpContent>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Upload { Id = 123, Status = "Your activity is being processed." });

            var result = await _uploadService.CreateUploadAsync(request, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            _mockHttpClient.Verify(
                c => c.PostAsync<Upload>(
                    "uploads",
                    It.IsAny<HttpContent>(),
                    It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Test]
        public async Task GetUploadAsync_WithValidId_CallsCorrectUrl()
        {
            const long uploadId = 456;
            var expectedUrl = $"uploads/{uploadId}";
            var upload = new Upload { Id = uploadId, Status = "Ready." };
            _mockHttpClient.Setup(c => c.GetAsync<Upload>(expectedUrl, It.IsAny<CancellationToken>()))
                           .ReturnsAsync(upload);

            var result = await _uploadService.GetUploadAsync(uploadId, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(uploadId));
            _mockHttpClient.Verify(c => c.GetAsync<Upload>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
