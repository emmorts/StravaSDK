using Moq;
using StravaSDK.Clients;
using StravaSDK.Subscriptions;
using StravaSDK.Subscriptions.Models;

namespace StravaSDK.Tests.Subscriptions;

[TestFixture]
public class SubscriptionServiceTests
{
    private Mock<IAuthenticationApiClient> _mockHttpClient;
    private StravaClientOptions _options;
    private ISubscriptionService _subscriptionService;

    [SetUp]
    public void Setup()
    {
        _mockHttpClient = new Mock<IAuthenticationApiClient>();
        _options = new StravaClientOptions
        {
            ClientId = "test_client_id",
            ClientSecret = "test_client_secret"
        };

        _subscriptionService = new SubscriptionService(_options, _mockHttpClient.Object);
    }

    [Test]
    public async Task CreateAsync_WithValidParameters_BuildsCorrectUrl()
    {
        const string callbackUrl = "https://myapp.com/strava-webhook";
        const string verifyToken = "my_secret_token";
        var expectedUrl =
            $"push_subscriptions?client_id={Uri.EscapeDataString(_options.ClientId!)}&client_secret={Uri.EscapeDataString(_options.ClientSecret!)}&callback_url={Uri.EscapeDataString(callbackUrl)}&verify_token={Uri.EscapeDataString(verifyToken)}";
        var response = new Subscription { Id = 12345 };

        _mockHttpClient
            .Setup(c => c.PostAsync<Subscription>(expectedUrl, It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _subscriptionService.CreateAsync(callbackUrl, verifyToken);

        Assert.That(result, Is.EqualTo(response.Id));
        _mockHttpClient.Verify(c => c.PostAsync<Subscription>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task ListAsync_BuildsCorrectUrl()
    {
        var expectedUrl =
            $"push_subscriptions?client_id={Uri.EscapeDataString(_options.ClientId!)}&client_secret={Uri.EscapeDataString(_options.ClientSecret!)}";
        var response = new List<Subscription> { new() { Id = 1 } };

        _mockHttpClient
            .Setup(c => c.GetAsync<List<Subscription>>(expectedUrl, It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var result = await _subscriptionService.ListAsync();

        Assert.That(result, Has.Count.EqualTo(1));
        _mockHttpClient.Verify(c => c.GetAsync<List<Subscription>>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task DeleteAsync_WithValidId_BuildsCorrectUrl()
    {
        const int subscriptionId = 54321;
        var expectedUrl =
            $"push_subscriptions/{subscriptionId}?client_id={Uri.EscapeDataString(_options.ClientId!)}&client_secret={Uri.EscapeDataString(_options.ClientSecret!)}";

        _mockHttpClient
            .Setup(c => c.DeleteAsync(expectedUrl, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        await _subscriptionService.DeleteAsync(subscriptionId);

        _mockHttpClient.Verify(c => c.DeleteAsync(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public void DeleteAsync_WithNonPositiveId_ThrowsArgumentOutOfRangeException()
    {
        Assert.ThrowsAsync<ArgumentOutOfRangeException>(() => _subscriptionService.DeleteAsync(0));
    }

    [Test]
    public void CreateAsync_WithoutClientCredentials_ThrowsInvalidOperationException()
    {
        var service = new SubscriptionService(new StravaClientOptions(), _mockHttpClient.Object);

        Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync("https://myapp.com/hook", "verify"));
    }
}
