using Moq;
using StravaSDK.Clients;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Uploads;
using StravaSDK.Uploads.Models;

namespace StravaSDK.Tests.Uploads;

[TestFixture]
public class UploadServiceTests
{
    private Mock<IStravaHttpClient> _mockHttpClient;
    private IUploadService _uploadService;

    [SetUp]
    public void Setup()
    {
        _mockHttpClient = new Mock<IStravaHttpClient>();
        _uploadService = new UploadService(_mockHttpClient.Object);
    }

    [Test]
    public async Task CreateAsync_WithValidRequest_SendsCorrectContent()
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

        var result = await _uploadService.CreateAsync(request);

        Assert.That(result.Id, Is.EqualTo(expectedResponse.Id));
        _mockHttpClient.Verify(
            c => c.PostAsync<Upload>(
                "uploads",
                It.IsAny<MultipartFormDataContent>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task CreateAsync_WithSportType_SendsRequestSuccessfully()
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

        var result = await _uploadService.CreateAsync(request);

        Assert.That(result.Id, Is.EqualTo(123));
        _mockHttpClient.Verify(
            c => c.PostAsync<Upload>(
                "uploads",
                It.IsAny<HttpContent>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GetAsync_WithValidId_CallsCorrectUrl()
    {
        const long uploadId = 456;
        var expectedUrl = $"uploads/{uploadId}";
        var upload = new Upload { Id = uploadId, Status = "Ready." };
        _mockHttpClient.Setup(c => c.GetAsync<Upload>(expectedUrl, It.IsAny<CancellationToken>()))
                       .ReturnsAsync(upload);

        var result = await _uploadService.GetAsync(uploadId);

        Assert.That(result.Id, Is.EqualTo(uploadId));
        _mockHttpClient.Verify(c => c.GetAsync<Upload>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task WaitForCompletionAsync_PollsUntilActivityIdIsPopulated()
    {
        const long uploadId = 789;
        _mockHttpClient.SetupSequence(c => c.GetAsync<Upload>($"uploads/{uploadId}", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Upload { Id = uploadId, Status = "Processing..." })
            .ReturnsAsync(new Upload { Id = uploadId, Status = "Your activity is ready.", ActivityId = 999 });

        var result = await _uploadService.WaitForCompletionAsync(
            uploadId,
            pollInterval: TimeSpan.FromMilliseconds(1),
            timeout: TimeSpan.FromSeconds(5));

        Assert.That(result.ActivityId, Is.EqualTo(999));
        _mockHttpClient.Verify(c => c.GetAsync<Upload>($"uploads/{uploadId}", It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Test]
    public async Task CreateAndWaitAsync_WhenImmediateCompletion_DoesNotPoll()
    {
        var request = new CreateUploadRequest
        {
            File = new MemoryStream([1, 2, 3]),
            FileName = "ride.fit",
            DataType = DataType.Fit
        };

        _mockHttpClient
            .Setup(c => c.PostAsync<Upload>("uploads", It.IsAny<HttpContent>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Upload { Id = 123, ActivityId = 555 });

        var result = await _uploadService.CreateAndWaitAsync(request);

        Assert.That(result.ActivityId, Is.EqualTo(555));
        _mockHttpClient.Verify(c => c.GetAsync<Upload>(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public void WaitForCompletionAsync_WhenUploadErrors_ThrowsStravaException()
    {
        const long uploadId = 789;
        _mockHttpClient
            .Setup(c => c.GetAsync<Upload>($"uploads/{uploadId}", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Upload { Id = uploadId, Error = "Duplicate of activity 42" });

        var ex = Assert.ThrowsAsync<StravaException>(() =>
            _uploadService.WaitForCompletionAsync(uploadId, TimeSpan.FromMilliseconds(1), TimeSpan.FromSeconds(5)));

        Assert.That(ex!.Message, Does.Contain("Duplicate of activity 42"));
    }

    [Test]
    public void WaitForCompletionAsync_WhenTimeoutExpires_ThrowsTimeoutException()
    {
        const long uploadId = 789;
        _mockHttpClient
            .Setup(c => c.GetAsync<Upload>($"uploads/{uploadId}", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Upload { Id = uploadId, Status = "Processing..." });

        Assert.ThrowsAsync<TimeoutException>(() =>
            _uploadService.WaitForCompletionAsync(
                uploadId,
                pollInterval: TimeSpan.FromMilliseconds(5),
                timeout: TimeSpan.FromMilliseconds(20)));
    }
}
