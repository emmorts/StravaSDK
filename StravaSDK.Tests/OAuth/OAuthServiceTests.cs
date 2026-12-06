using Moq;
using StravaSDK.OAuth;
using StravaSDK.OAuth.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK.Tests.OAuth
{
    [TestFixture]
    public class OAuthServiceTests
    {
        private Mock<IAuthenticationApiClient> _mockHttpClient;
        private OAuth2StravaClientConfiguration _oauthConfig;
        private IOAuthService _oauthService;

        [SetUp]
        public void Setup()
        {
            _mockHttpClient = new Mock<IAuthenticationApiClient>();
            _oauthConfig = new OAuth2StravaClientConfiguration
            {
                ClientId = "test_client_id",
                ClientSecret = "test_client_secret",
                RedirectUri = "http://localhost/exchange_token"
            };

            _oauthService = new OAuthService(_oauthConfig, _mockHttpClient.Object);
        }

        [Test]
        public async Task RefreshTokenAsync_WithValidToken_BuildsCorrectUrl()
        {
            const string refreshToken = "valid_refresh_token";
            var expectedUrl = $"oauth/token?client_id={_oauthConfig.ClientId}&client_secret={_oauthConfig.ClientSecret}&grant_type=refresh_token&refresh_token={refreshToken}";
            var response = new RefreshTokenResponse
            {
                AccessToken = "new_access_token",
                TokenType = "Bearer",
                RefreshToken = "new_refresh_token",
                Scope = "read"
            };

            _mockHttpClient
                .Setup(c => c.PostAsync<RefreshTokenResponse>(expectedUrl, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _oauthService.RefreshTokenAsync(refreshToken, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.AccessToken, Is.EqualTo(response.AccessToken));
            _mockHttpClient.Verify(c => c.PostAsync<RefreshTokenResponse>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public void GetRequestAccessUri_WithScopesAndState_BuildsCorrectUri()
        {
            const Scope scopes = Scope.ActivityReadAll | Scope.ProfileReadAll;
            const string state = "test_state";
            const string expectedScopeString = "profile:read_all,activity:read_all";
            
            var result = _oauthService.GetRequestAccessUri(scopes, state);

            Assert.That(result.ToString(), Does.StartWith("https://www.strava.com/oauth/authorize"));
            Assert.That(result.Query, Does.Contain($"client_id={_oauthConfig.ClientId}"));
            Assert.That(result.Query, Does.Contain($"scope={expectedScopeString}"));
            Assert.That(result.Query, Does.Contain($"state={state}"));
            Assert.That(result.Query, Does.Contain("response_type=code"));
            Assert.That(result.Query, Does.Contain("approval_prompt=auto"));
        }

        [Test]
        public async Task GetTokenAsync_WithValidCode_BuildsCorrectUrl()
        {
            const string code = "valid_auth_code";
            var expectedUrl = $"oauth/token?client_id={_oauthConfig.ClientId}&client_secret={_oauthConfig.ClientSecret}&grant_type=authorization_code&code={code}";
            var response = new GetTokenResponse
            {
                AccessToken = "new_access_token",
                RefreshToken = "new_refresh_token",
                Scope = "read"
            };

            _mockHttpClient
                .Setup(c => c.PostAsync<GetTokenResponse>(expectedUrl, It.IsAny<CancellationToken>()))
                .ReturnsAsync(response);

            var result = await _oauthService.GetTokenAsync(code, CancellationToken.None);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.AccessToken, Is.EqualTo(response.AccessToken));
            _mockHttpClient.Verify(c => c.PostAsync<GetTokenResponse>(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Test]
        public async Task RevokeTokenAsync_WithAccessToken_PostsFormWithBasicAuth()
        {
            const string token = "token_to_revoke";
            string? body = null;
            string? userName = null;
            string? password = null;

            _mockHttpClient
                .Setup(c => c.PostAsync(
                    "https://www.strava.com/oauth/revoke",
                    It.IsAny<System.Net.Http.HttpContent>(),
                    _oauthConfig.ClientId!,
                    _oauthConfig.ClientSecret!,
                    It.IsAny<CancellationToken>()))
                .Callback<string, System.Net.Http.HttpContent, string, string, CancellationToken>(
                    (_, content, user, pass, _) =>
                    {
                        body = content.ReadAsStringAsync().GetAwaiter().GetResult();
                        userName = user;
                        password = pass;
                    })
                .Returns(Task.CompletedTask);

            await _oauthService.RevokeTokenAsync(token, isRefreshToken: false, CancellationToken.None);

            Assert.That(userName, Is.EqualTo(_oauthConfig.ClientId));
            Assert.That(password, Is.EqualTo(_oauthConfig.ClientSecret));
            Assert.That(body, Is.EqualTo("token=token_to_revoke&token_type_hint=access_token"));
        }

        [Test]
        public async Task DeauthorizeAsync_WithValidToken_BuildsCorrectUrl()
        {
            const string accessToken = "token_to_deauthorize";
            const string expectedUrl = $"https://www.strava.com/oauth/deauthorize?access_token={accessToken}";
            
            _mockHttpClient
                .Setup(c => c.PostAsync(expectedUrl, It.IsAny<CancellationToken>()))
                .Returns(Task.FromResult(new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK)));

            await _oauthService.DeauthorizeAsync(accessToken, CancellationToken.None);

            _mockHttpClient.Verify(c => c.PostAsync(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
