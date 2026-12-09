using Moq;
using StravaSDK.Clients;
using StravaSDK.OAuth;
using StravaSDK.OAuth.Models;
using StravaSDK.TokenManagement;

namespace StravaSDK.Tests.OAuth;

[TestFixture]
public class OAuthServiceTests
{
    private Mock<IAuthenticationApiClient> _mockHttpClient;
    private StravaClientOptions _options;
    private IOAuthService _oauthService;

    [SetUp]
    public void Setup()
    {
        _mockHttpClient = new Mock<IAuthenticationApiClient>();
        _options = new StravaClientOptions
        {
            ClientId = "test_client_id",
            ClientSecret = "test_client_secret",
            RedirectUri = "http://localhost/exchange_token"
        };

        _oauthService = new OAuthService(_options, _mockHttpClient.Object);
    }

    [Test]
    public async Task RefreshTokenAsync_WithValidToken_PostsFormBodyWithoutQuerySecrets()
    {
        const string refreshToken = "valid_refresh_token";
        string? formBody = null;
        var response = new RefreshTokenResponse
        {
            AccessToken = "new_access_token",
            TokenType = "Bearer",
            RefreshToken = "new_refresh_token",
            Scope = "read"
        };

        _mockHttpClient
            .Setup(c => c.PostAsync<RefreshTokenResponse>("oauth/token", It.IsAny<HttpContent>(), It.IsAny<CancellationToken>()))
            .Callback<string, HttpContent, CancellationToken>((_, content, _) =>
                formBody = content.ReadAsStringAsync().GetAwaiter().GetResult())
            .ReturnsAsync(response);

        var result = await _oauthService.RefreshTokenAsync(refreshToken);

        Assert.That(result.AccessToken, Is.EqualTo(response.AccessToken));
        Assert.That(formBody, Is.EqualTo(
            $"client_id={_options.ClientId}&client_secret={_options.ClientSecret}&grant_type=refresh_token&refresh_token={refreshToken}"));
        _mockHttpClient.Verify(
            c => c.PostAsync<RefreshTokenResponse>("oauth/token", It.IsAny<HttpContent>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void GetAuthorizationUri_WithScopesAndState_BuildsCorrectUri()
    {
        const Scope scopes = Scope.ActivityReadAll | Scope.ProfileReadAll;
        const string state = "test state+1";
        const string expectedScopeString = "profile:read_all,activity:read_all";

        var result = _oauthService.GetAuthorizationUri(scopes, state);

        Assert.That(result.ToString(), Does.StartWith("https://www.strava.com/oauth/authorize"));
        Assert.That(result.Query, Does.Contain($"client_id={_options.ClientId}"));
        Assert.That(result.Query, Does.Contain($"scope={expectedScopeString}"));
        Assert.That(result.Query, Does.Contain($"state={Uri.EscapeDataString(state)}"));
        Assert.That(result.Query, Does.Contain("response_type=code"));
        Assert.That(result.Query, Does.Contain("approval_prompt=auto"));
    }

    [Test]
    public async Task ExchangeCodeAsync_WithValidCode_PostsFormBodyWithoutQuerySecrets()
    {
        const string code = "valid_auth_code";
        string? formBody = null;
        var response = new GetTokenResponse
        {
            AccessToken = "new_access_token",
            RefreshToken = "new_refresh_token",
            Scope = "read",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(6).ToUnixTimeSeconds()
        };

        _mockHttpClient
            .Setup(c => c.PostAsync<GetTokenResponse>("oauth/token", It.IsAny<HttpContent>(), It.IsAny<CancellationToken>()))
            .Callback<string, HttpContent, CancellationToken>((_, content, _) =>
                formBody = content.ReadAsStringAsync().GetAwaiter().GetResult())
            .ReturnsAsync(response);

        var result = await _oauthService.ExchangeCodeAsync(code);

        Assert.That(result.AccessToken, Is.EqualTo(response.AccessToken));
        Assert.That(formBody, Is.EqualTo(
            $"client_id={_options.ClientId}&client_secret={_options.ClientSecret}&grant_type=authorization_code&code={code}"));
        _mockHttpClient.Verify(
            c => c.PostAsync<GetTokenResponse>("oauth/token", It.IsAny<HttpContent>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task ExchangeCodeAsync_WithTokenManager_StoresTokenUnderDefaultOrExplicitKey()
    {
        const string code = "auth_code";
        var response = new GetTokenResponse
        {
            AccessToken = "stored_access",
            RefreshToken = "stored_refresh",
            Scope = "read",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(6).ToUnixTimeSeconds()
        };

        _mockHttpClient
            .Setup(c => c.PostAsync<GetTokenResponse>("oauth/token", It.IsAny<HttpContent>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        var tokenStore = new MemoryTokenStore();
        var tokenManager = new TokenManager(tokenStore, _oauthService, new TokenRefreshCoordinator());
        var oauthWithStore = new OAuthService(_options, _mockHttpClient.Object, tokenManager);

        await oauthWithStore.ExchangeCodeAsync(code, tokenKey: "athlete:42");

        var stored = await tokenStore.GetTokenAsync("athlete:42");
        Assert.That(stored, Is.Not.Null);
        Assert.That(stored!.AccessToken, Is.EqualTo("stored_access"));

        await oauthWithStore.ExchangeCodeAsync(code, storeToken: false);
        Assert.That(await tokenStore.HasTokenAsync(_options.ClientId!), Is.False);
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
                It.IsAny<HttpContent>(),
                _options.ClientId!,
                _options.ClientSecret!,
                It.IsAny<CancellationToken>()))
            .Callback<string, HttpContent, string, string, CancellationToken>(
                (_, content, user, pass, _) =>
                {
                    body = content.ReadAsStringAsync().GetAwaiter().GetResult();
                    userName = user;
                    password = pass;
                })
            .Returns(Task.CompletedTask);

        await _oauthService.RevokeTokenAsync(token, isRefreshToken: false);

        Assert.That(userName, Is.EqualTo(_options.ClientId));
        Assert.That(password, Is.EqualTo(_options.ClientSecret));
        Assert.That(body, Is.EqualTo("token=token_to_revoke&token_type_hint=access_token"));
    }

    [Test]
    public async Task DeauthorizeAsync_WithValidToken_BuildsEscapedUrl()
    {
        const string accessToken = "token+to/deauthorize";
        var expectedUrl = $"https://www.strava.com/oauth/deauthorize?access_token={Uri.EscapeDataString(accessToken)}";

        _mockHttpClient
            .Setup(c => c.PostAsync(expectedUrl, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        await _oauthService.DeauthorizeAsync(accessToken);

        _mockHttpClient.Verify(c => c.PostAsync(expectedUrl, It.IsAny<CancellationToken>()), Times.Once);
    }
}
