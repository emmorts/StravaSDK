using Moq;
using StravaSDK.Activities;
using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Clients.Exceptions;

namespace StravaSDK.Tests.Activities;

[TestFixture]
public class ActivityServiceTests
{
    private Mock<IStravaHttpClient> _mockHttpClient;
    private IActivityService _activityService;

    [SetUp]
    public void Setup()
    {
        _mockHttpClient = new Mock<IStravaHttpClient>();
        _activityService = new ActivityService(_mockHttpClient.Object);
    }

    [Test]
    public async Task GetAsync_WithValidId_BuildsCorrectUrl()
    {
        const long testActivityId = 12345;
        var expectedUrl = $"activities/{testActivityId}";
        var detailedActivity = new DetailedActivity { Id = testActivityId, Name = "Test Ride" };

        _mockHttpClient
            .Setup(c => c.GetAsync<DetailedActivity>(expectedUrl, It.IsAny<CancellationToken>()))
            .ReturnsAsync(detailedActivity);

        var result = await _activityService.GetAsync(testActivityId);

        Assert.That(result.Id, Is.EqualTo(testActivityId));
        _mockHttpClient.Verify(
            c => c.GetAsync<DetailedActivity>(expectedUrl, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void GetAsync_WhenEmptyBody_ThrowsStravaException()
    {
        _mockHttpClient
            .Setup(c => c.GetAsync<DetailedActivity>("activities/123", It.IsAny<CancellationToken>()))
            .ReturnsAsync((DetailedActivity?)null);

        Assert.ThrowsAsync<StravaException>(() => _activityService.GetAsync(123));
    }

    [Test]
    public async Task ListAsync_WithAllParameters_BuildsCorrectUrl()
    {
        var before = DateTimeOffset.FromUnixTimeSeconds(1672531199);
        var after = DateTimeOffset.FromUnixTimeSeconds(1640995200);
        const int page = 2;
        const int perPage = 15;
        var expectedUrl = $"athlete/activities?page={page}&per_page={perPage}&before=1672531199&after=1640995200";

        _mockHttpClient
            .Setup(c => c.GetAsync<List<SummaryActivity>>(expectedUrl, It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var result = await _activityService.ListAsync(before, after, page, perPage);

        Assert.That(result, Is.Empty);
        _mockHttpClient.Verify(
            c => c.GetAsync<List<SummaryActivity>>(expectedUrl, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ListAsync_WhenEmptyBody_ReturnsEmptyReadOnlyList()
    {
        _mockHttpClient
            .Setup(c => c.GetAsync<List<SummaryActivity>>("athlete/activities?page=1&per_page=30", It.IsAny<CancellationToken>()))
            .ReturnsAsync((List<SummaryActivity>?)null);

        var result = await _activityService.ListAsync();

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetCommentsAsync_EncodesAfterCursor()
    {
        const long activityId = 123;
        string? requestedUrl = null;
        _mockHttpClient
            .Setup(c => c.GetAsync<List<Comment>>(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback<string, CancellationToken>((url, _) => requestedUrl = url)
            .ReturnsAsync([]);

        await _activityService.GetCommentsAsync(activityId, afterCursor: "abc+/=");

        Assert.That(requestedUrl, Does.Contain("after_cursor=abc%2B%2F%3D"));
    }

    [Test]
    public void GetCommentsAsync_WithInvalidPageSize_ThrowsArgumentOutOfRangeException()
    {
        Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            _activityService.GetCommentsAsync(123, pageSize: 0));
    }

    [Test]
    public async Task CreateAsync_WithValidRequest_SendsFormBody()
    {
        var request = new CreateActivityRequest
        {
            Name = "Morning Run",
            SportType = "Run",
            StartDateLocal = new DateTime(2025, 7, 16, 8, 0, 0),
            ElapsedTime = 3600,
            Distance = 5000,
            Visibility = "only_me",
            Tags = new ActivityTags { WithPet = true, Recovery = false }
        };
        var expectedResponse = new DetailedActivity { Id = 98765, Name = request.Name };
        string? formBody = null;

        _mockHttpClient
            .Setup(c => c.PostAsync<DetailedActivity>(
                "activities",
                It.IsAny<HttpContent>(),
                It.IsAny<CancellationToken>()))
            .Callback<string, HttpContent, CancellationToken>((_, content, _) =>
                formBody = content.ReadAsStringAsync().GetAwaiter().GetResult())
            .ReturnsAsync(expectedResponse);

        var result = await _activityService.CreateAsync(request);

        Assert.That(result.Id, Is.EqualTo(expectedResponse.Id));
        Assert.That(formBody, Is.Not.Null);

        var decoded = Uri.UnescapeDataString(formBody!.Replace('+', ' '));
        Assert.That(decoded, Does.Contain("name=Morning Run"));
        Assert.That(decoded, Does.Contain("sport_type=Run"));
        Assert.That(decoded, Does.Contain("start_date_local=2025-07-16T08:00:00"));
        Assert.That(decoded, Does.Contain("elapsed_time=3600"));
        Assert.That(decoded, Does.Contain("distance=5000"));
        Assert.That(decoded, Does.Contain("visibility=only_me"));
        Assert.That(decoded, Does.Contain("tags[WithPet]=true"));
        Assert.That(decoded, Does.Contain("tags[Recovery]=false"));
    }

    [Test]
    public async Task UpdateAsync_WithValidRequest_SendsCorrectBodyAndUrl()
    {
        const long activityId = 555444;
        var request = new UpdatableActivity { Description = "A new description" };
        var expectedUrl = $"activities/{activityId}";
        var expectedResponse = new DetailedActivity { Id = activityId, Description = request.Description };

        _mockHttpClient
            .Setup(c => c.PutAsync<UpdatableActivity, DetailedActivity>(
                expectedUrl,
                It.IsAny<UpdatableActivity>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedResponse);

        var result = await _activityService.UpdateAsync(activityId, request);

        Assert.That(result.Description, Is.EqualTo(request.Description));
        _mockHttpClient.Verify(
            c => c.PutAsync<UpdatableActivity, DetailedActivity>(
                expectedUrl,
                It.Is<UpdatableActivity>(req => req.Description == request.Description),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void GetStreamsAsync_WithNoKeys_ThrowsArgumentException()
    {
        const long activityId = 112233;
        var emptyKeys = new List<StreamType>();

        Assert.That(
            () => _activityService.GetStreamsAsync(activityId, emptyKeys),
            Throws.TypeOf<ArgumentException>());
    }

    [Test]
    public async Task ListAllAsync_PaginatesUntilPartialPageIsReturned()
    {
        _mockHttpClient
            .Setup(c => c.GetAsync<List<SummaryActivity>>("athlete/activities?page=1&per_page=2", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new SummaryActivity { Id = 1 }, new SummaryActivity { Id = 2 }]);

        _mockHttpClient
            .Setup(c => c.GetAsync<List<SummaryActivity>>("athlete/activities?page=2&per_page=2", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new SummaryActivity { Id = 3 }]);

        var allActivities = new List<SummaryActivity>();

        await foreach (var activity in _activityService.ListAllAsync(perPage: 2))
        {
            allActivities.Add(activity);
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(allActivities, Has.Count.EqualTo(3));
            Assert.That(allActivities.Any(a => a.Id == 1), Is.True);
            Assert.That(allActivities.Any(a => a.Id == 2), Is.True);
            Assert.That(allActivities.Any(a => a.Id == 3), Is.True);
        }

        _mockHttpClient.Verify(c => c.GetAsync<List<SummaryActivity>>("athlete/activities?page=1&per_page=2", It.IsAny<CancellationToken>()), Times.Once);
        _mockHttpClient.Verify(c => c.GetAsync<List<SummaryActivity>>("athlete/activities?page=2&per_page=2", It.IsAny<CancellationToken>()), Times.Once);
        _mockHttpClient.Verify(c => c.GetAsync<List<SummaryActivity>>("athlete/activities?page=3&per_page=2", It.IsAny<CancellationToken>()), Times.Never);
    }

    [Test]
    public async Task ListAllAsync_PaginatesUntilEmptyPageIsReturned()
    {
        _mockHttpClient
            .Setup(c => c.GetAsync<List<SummaryActivity>>("athlete/activities?page=1&per_page=2", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new SummaryActivity { Id = 1 }, new SummaryActivity { Id = 2 }]);

        _mockHttpClient
            .Setup(c => c.GetAsync<List<SummaryActivity>>("athlete/activities?page=2&per_page=2", It.IsAny<CancellationToken>()))
            .ReturnsAsync([new SummaryActivity { Id = 3 }, new SummaryActivity { Id = 4 }]);

        _mockHttpClient
            .Setup(c => c.GetAsync<List<SummaryActivity>>("athlete/activities?page=3&per_page=2", It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        var allActivities = new List<SummaryActivity>();

        await foreach (var activity in _activityService.ListAllAsync(perPage: 2))
        {
            allActivities.Add(activity);
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(allActivities, Has.Count.EqualTo(4));
            Assert.That(allActivities.Any(a => a.Id == 1), Is.True);
            Assert.That(allActivities.Any(a => a.Id == 2), Is.True);
            Assert.That(allActivities.Any(a => a.Id == 3), Is.True);
            Assert.That(allActivities.Any(a => a.Id == 4), Is.True);
        }

        _mockHttpClient.Verify(c => c.GetAsync<List<SummaryActivity>>("athlete/activities?page=1&per_page=2", It.IsAny<CancellationToken>()), Times.Once);
        _mockHttpClient.Verify(c => c.GetAsync<List<SummaryActivity>>("athlete/activities?page=2&per_page=2", It.IsAny<CancellationToken>()), Times.Once);
        _mockHttpClient.Verify(c => c.GetAsync<List<SummaryActivity>>("athlete/activities?page=3&per_page=2", It.IsAny<CancellationToken>()), Times.Once);
    }
}
