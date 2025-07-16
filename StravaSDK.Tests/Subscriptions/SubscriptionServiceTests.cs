using Moq;
using StravaSDK.Subscriptions;
using StravaSDK.Subscriptions.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using System.Web;

namespace StravaSDK.Tests.Subscriptions
{
    [TestFixture]
    public class SubscriptionServiceTests
    {
        private Mock<IAuthenticationApiClient> _mockHttpClient;
        private OAuth2StravaClientConfiguration _oauthConfig;
        private ISubscriptionService _subscriptionService;

        [SetUp]
        public void Setup()
        {
            _mockHttpClient = new Mock<IAuthenticationApiClient>();
            _oauthConfig = new OAuth2StravaClientConfiguration
            {
                ClientId = "test_client_id",
                ClientSecret = "test_client_secret"
            };
            
            _subscriptionService = new SubscriptionService(_oauthConfig, _mockHttpClient.Object);
        }

        [Test]
        public async Task CreateSubscriptionAsync_WithValidParameters_BuildsCorrectUrl()
        {
            const string callbackUrl = "https://myapp.com/strava-webhook";
            const string verifyToken = "my_secret_token";
            var expectedUrl = $"push_subscriptions?client_id={_oauthConfig.ClientId}&client_secret={_oauthConfig.ClientSecret}&callback_url={HttpUtility.UrlEncode(callbackUrl)}&verify_token={verifyToken}";
            var response = new Subscription { Id = 12345 };

            _mockHttpClient
                .Setup(c => c.PostAsync<Subscription>(expectedUrl, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _subscriptionService.CreateSubscriptionAsync(callbackUrl, verifyToken, CancellationToken.None);

            Assert.That(result, Is.EqualTo(response.Id));
            _mockHttpClient.Verify(c => c.PostAsync<Subscription>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task ListSubscriptionsAsync_BuildsCorrectUrl()
        {
            var expectedUrl = $"push_subscriptions?client_id={_oauthConfig.ClientId}&client_secret={_oauthConfig.ClientSecret}";
            var response = new List<Subscription> { new() { Id = 1 } };

            _mockHttpClient
                .Setup(c => c.GetAsync<IEnumerable<Subscription>>(expectedUrl, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _subscriptionService.ListSubscriptionsAsync(CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            _mockHttpClient.Verify(c => c.GetAsync<IEnumerable<Subscription>>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task DeleteSubscriptionAsync_WithValidId_BuildsCorrectUrl()
        {
            const int subscriptionId = 54321;
            var expectedUrl = $"push_subscriptions/{subscriptionId}?client_id={_oauthConfig.ClientId}&client_secret={_oauthConfig.ClientSecret}";

            _mockHttpClient
                .Setup(c => c.DeleteAsync(expectedUrl, It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);

            await _subscriptionService.DeleteSubscriptionAsync(subscriptionId, CancellationToken.None);

            _mockHttpClient.Verify(c => c.DeleteAsync(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
