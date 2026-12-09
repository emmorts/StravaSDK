using Moq;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Common;
using StravaSDK.OAuth;
using StravaSDK.OAuth.Models;
using StravaSDK.TokenManagement;

namespace StravaSDK.Tests.TokenManagement;

[TestFixture]
public class TokenManagerTests
{
    private static TokenManager CreateTokenManager(
        Mock<ITokenStore> tokenStore,
        Mock<IOAuthService> oauthService,
        TokenRefreshCoordinator? coordinator = null)
    {
        return new TokenManager(
            tokenStore.Object,
            oauthService.Object,
            coordinator ?? new TokenRefreshCoordinator());
    }

    private static OAuthToken CreateToken(
        string accessToken = "access",
        string refreshToken = "refresh",
        DateTimeOffset? expiresAt = null) =>
        new()
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = expiresAt ?? DateTimeOffset.UtcNow.AddHours(1),
            TokenType = "Bearer"
        };

    [Test]
    public async Task GetValidAccessTokenAsync_WhenTokenIsFresh_ReturnsWithoutRefresh()
    {
        const string clientId = "test-client";
        var freshToken = CreateToken();

        var tokenStore = new Mock<ITokenStore>();
        tokenStore.Setup(s => s.GetTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(freshToken);

        var oauthService = new Mock<IOAuthService>();
        var tokenManager = CreateTokenManager(tokenStore, oauthService);

        var accessToken = await tokenManager.GetValidAccessTokenAsync(clientId);

        Assert.That(accessToken, Is.EqualTo("access"));
        oauthService.Verify(
            s => s.RefreshTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task GetValidAccessTokenAsync_WhenTokenIsNearExpiration_RefreshesAndStoresNewToken()
    {
        const string clientId = "test-client";
        var nearExpiredToken = CreateToken(expiresAt: DateTimeOffset.UtcNow.AddMinutes(2));
        var refreshResponse = new RefreshTokenResponse
        {
            AccessToken = "new-access",
            RefreshToken = "new-refresh",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
            TokenType = "Bearer",
            Scope = "read"
        };

        var tokenStore = new Mock<ITokenStore>();
        tokenStore.Setup(s => s.GetTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(nearExpiredToken);

        var oauthService = new Mock<IOAuthService>();
        oauthService.Setup(s => s.RefreshTokenAsync(nearExpiredToken.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshResponse);

        var tokenManager = CreateTokenManager(tokenStore, oauthService);

        var accessToken = await tokenManager.GetValidAccessTokenAsync(clientId);

        Assert.That(accessToken, Is.EqualTo("new-access"));
        tokenStore.Verify(
            s => s.StoreTokenAsync(
                clientId,
                It.Is<OAuthToken>(t => t.AccessToken == "new-access" && t.RefreshToken == "new-refresh"),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GetValidAccessTokenAsync_WhenRefreshTokenIsInvalid_WrapsInTokenRefreshException()
    {
        const string clientId = "test-client";
        var expiredToken = CreateToken(expiresAt: DateTimeOffset.UtcNow.AddHours(-1));

        var tokenStore = new Mock<ITokenStore>();
        tokenStore.Setup(s => s.GetTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expiredToken);

        var oauthService = new Mock<IOAuthService>();
        oauthService.Setup(s => s.RefreshTokenAsync(expiredToken.RefreshToken, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new StravaBadRequestException(new Fault
            {
                Message = "Bad Request",
                Errors =
                [
                    new Error
                    {
                        Resource = "RefreshToken",
                        Field = "refresh_token",
                        Code = "invalid"
                    }
                ]
            }));

        var tokenManager = CreateTokenManager(tokenStore, oauthService);

        var ex = Assert.ThrowsAsync<TokenRefreshException>(async () =>
            await tokenManager.GetValidAccessTokenAsync(clientId, CancellationToken.None));

        Assert.That(ex!.Message, Does.Contain("re-authorize"));
        Assert.That(ex.InnerException, Is.TypeOf<StravaBadRequestException>());
    }

    [Test]
    public async Task GetValidAccessTokenAsync_WhenTerminalFailure_RemovesTokenFromStore()
    {
        const string clientId = "test-client";
        var expiredToken = CreateToken(expiresAt: DateTimeOffset.UtcNow.AddHours(-1));

        var tokenStore = new Mock<ITokenStore>();
        tokenStore.Setup(s => s.GetTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expiredToken);

        var oauthService = new Mock<IOAuthService>();
        oauthService.Setup(s => s.RefreshTokenAsync(expiredToken.RefreshToken, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new StravaBadRequestException(new Fault
            {
                Message = "Bad Request",
                Error = "invalid_grant"
            }));

        var tokenManager = CreateTokenManager(tokenStore, oauthService);

        Assert.ThrowsAsync<TokenRefreshException>(async () =>
            await tokenManager.GetValidAccessTokenAsync(clientId, CancellationToken.None));

        tokenStore.Verify(s => s.RemoveTokenAsync(clientId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Test]
    public async Task GetValidAccessTokenAsync_WhenTerminalFailureIsCached_FailsFastWithoutCallingOAuth()
    {
        const string clientId = "test-client";
        var expiredToken = CreateToken(expiresAt: DateTimeOffset.UtcNow.AddHours(-1));
        var coordinator = new TokenRefreshCoordinator();

        var tokenStore = new Mock<ITokenStore>();
        tokenStore.Setup(s => s.GetTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expiredToken);

        var oauthService = new Mock<IOAuthService>();
        oauthService.Setup(s => s.RefreshTokenAsync(expiredToken.RefreshToken, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new StravaBadRequestException(new Fault
            {
                Message = "Bad Request",
                Error = "invalid_grant"
            }));

        var tokenManager = CreateTokenManager(tokenStore, oauthService, coordinator);

        Assert.ThrowsAsync<TokenRefreshException>(async () =>
            await tokenManager.GetValidAccessTokenAsync(clientId, CancellationToken.None));

        oauthService.Invocations.Clear();

        var ex = Assert.ThrowsAsync<TokenRefreshException>(async () =>
            await tokenManager.GetValidAccessTokenAsync(clientId, CancellationToken.None));

        Assert.That(ex!.Message, Does.Contain("re-authorize"));
        oauthService.Verify(
            s => s.RefreshTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task GetValidAccessTokenAsync_WhenConcurrentRequests_OnlyRefreshesOnce()
    {
        const string clientId = "test-client";
        var expiredToken = CreateToken(expiresAt: DateTimeOffset.UtcNow.AddHours(-1));
        var refreshGate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var refreshResponse = new RefreshTokenResponse
        {
            AccessToken = "new-access",
            RefreshToken = "new-refresh",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
            TokenType = "Bearer",
            Scope = "read"
        };

        var tokenStore = new Mock<ITokenStore>();
        tokenStore.Setup(s => s.GetTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expiredToken);

        var oauthService = new Mock<IOAuthService>();
        oauthService.Setup(s => s.RefreshTokenAsync(expiredToken.RefreshToken, It.IsAny<CancellationToken>()))
            .Returns(async () =>
            {
                await refreshGate.Task;
                return refreshResponse;
            });

        var tokenManager = CreateTokenManager(tokenStore, oauthService);

        var firstRequest = tokenManager.GetValidAccessTokenAsync(clientId);
        var secondRequest = tokenManager.GetValidAccessTokenAsync(clientId);

        await Task.Delay(50);
        refreshGate.SetResult(true);

        var results = await Task.WhenAll(firstRequest, secondRequest);

        Assert.That(results, Is.All.EqualTo("new-access"));
        oauthService.Verify(
            s => s.RefreshTokenAsync(expiredToken.RefreshToken, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task GetValidAccessTokenAsync_WhenConcurrentRequests_PropagatesSameException()
    {
        const string clientId = "test-client";
        var expiredToken = CreateToken(expiresAt: DateTimeOffset.UtcNow.AddHours(-1));
        var refreshGate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        var tokenStore = new Mock<ITokenStore>();
        tokenStore.Setup(s => s.GetTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expiredToken);

        var oauthService = new Mock<IOAuthService>();
        oauthService.Setup(s => s.RefreshTokenAsync(expiredToken.RefreshToken, It.IsAny<CancellationToken>()))
            .Returns(async () =>
            {
                await refreshGate.Task;
                throw new StravaBadRequestException(new Fault { Message = "Bad Request", Error = "invalid_grant" });
            });

        var tokenManager = CreateTokenManager(tokenStore, oauthService);

        var firstRequest = tokenManager.GetValidAccessTokenAsync(clientId);
        var secondRequest = tokenManager.GetValidAccessTokenAsync(clientId);

        await Task.Delay(50);
        refreshGate.SetResult(true);

        Assert.ThrowsAsync<TokenRefreshException>(async () => await firstRequest);
        Assert.ThrowsAsync<TokenRefreshException>(async () => await secondRequest);

        oauthService.Verify(
            s => s.RefreshTokenAsync(expiredToken.RefreshToken, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task RefreshTokenAsync_WhenTokenExists_ForcesRefreshEvenIfNotExpired()
    {
        const string clientId = "test-client";
        var freshToken = CreateToken();
        var refreshResponse = new RefreshTokenResponse
        {
            AccessToken = "forced-access",
            RefreshToken = "forced-refresh",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(2).ToUnixTimeSeconds(),
            TokenType = "Bearer",
            Scope = "read"
        };

        var tokenStore = new Mock<ITokenStore>();
        tokenStore.Setup(s => s.GetTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(freshToken);

        var oauthService = new Mock<IOAuthService>();
        oauthService.Setup(s => s.RefreshTokenAsync(freshToken.RefreshToken, It.IsAny<CancellationToken>()))
            .ReturnsAsync(refreshResponse);

        var tokenManager = CreateTokenManager(tokenStore, oauthService);

        var accessToken = await tokenManager.RefreshTokenAsync(clientId);

        Assert.That(accessToken, Is.EqualTo("forced-access"));
        oauthService.Verify(
            s => s.RefreshTokenAsync(freshToken.RefreshToken, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task StoreTokenAsync_ClearsCachedTerminalFailure()
    {
        const string clientId = "test-client";
        var expiredToken = CreateToken(expiresAt: DateTimeOffset.UtcNow.AddHours(-1));
        var coordinator = new TokenRefreshCoordinator();

        var tokenStore = new Mock<ITokenStore>();
        tokenStore.Setup(s => s.GetTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expiredToken);

        var oauthService = new Mock<IOAuthService>();
        oauthService.Setup(s => s.RefreshTokenAsync(expiredToken.RefreshToken, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new StravaBadRequestException(new Fault
            {
                Message = "Bad Request",
                Error = "invalid_grant"
            }));

        var tokenManager = CreateTokenManager(tokenStore, oauthService, coordinator);

        Assert.ThrowsAsync<TokenRefreshException>(async () =>
            await tokenManager.GetValidAccessTokenAsync(clientId));

        await tokenManager.StoreTokenAsync(clientId, CreateToken(accessToken: "reauthorized"));

        oauthService.Setup(s => s.RefreshTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RefreshTokenResponse
            {
                AccessToken = "refreshed",
                RefreshToken = "refreshed-refresh",
                ExpiresAt = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
                TokenType = "Bearer",
                Scope = "read"
            });

        var accessToken = await tokenManager.GetValidAccessTokenAsync(clientId);

        Assert.That(accessToken, Is.EqualTo("refreshed"));
    }

    [Test]
    public async Task RefreshTokenAsync_WhenConcurrentWithGetValid_UsesSeparateCoalesceAndRefreshesIndependently()
    {
        const string clientId = "test-client";
        var nearExpiredToken = CreateToken(expiresAt: DateTimeOffset.UtcNow.AddMinutes(2));
        var refreshGate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var refreshResponse = new RefreshTokenResponse
        {
            AccessToken = "new-access",
            RefreshToken = "new-refresh",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
            TokenType = "Bearer",
            Scope = "read"
        };

        var tokenStore = new Mock<ITokenStore>();
        tokenStore.Setup(s => s.GetTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(nearExpiredToken);
        tokenStore.Setup(s => s.StoreTokenAsync(clientId, It.IsAny<OAuthToken>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var oauthCallCount = 0;
        var oauthService = new Mock<IOAuthService>();
        oauthService.Setup(s => s.RefreshTokenAsync(nearExpiredToken.RefreshToken, It.IsAny<CancellationToken>()))
            .Returns(async () =>
            {
                Interlocked.Increment(ref oauthCallCount);
                await refreshGate.Task;
                return refreshResponse;
            });

        var tokenManager = CreateTokenManager(tokenStore, oauthService);

        var getValidTask = tokenManager.GetValidAccessTokenAsync(clientId);
        var forceRefreshTask = tokenManager.RefreshTokenAsync(clientId);

        await Task.Delay(50);
        refreshGate.SetResult(true);

        await Task.WhenAll(getValidTask, forceRefreshTask);

        Assert.That(oauthCallCount, Is.EqualTo(2));
    }

    [Test]
    public async Task StoreTokenAsync_WhenRefreshInFlight_DoesNotOverwriteNewToken()
    {
        const string clientId = "test-client";
        var expiredToken = CreateToken(
            accessToken: "old-access",
            refreshToken: "old-refresh",
            expiresAt: DateTimeOffset.UtcNow.AddHours(-1));
        var reauthorizedToken = CreateToken(
            accessToken: "reauthorized-access",
            refreshToken: "reauthorized-refresh",
            expiresAt: DateTimeOffset.UtcNow.AddHours(2));
        var refreshGate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var refreshResponse = new RefreshTokenResponse
        {
            AccessToken = "stale-refresh-access",
            RefreshToken = "stale-refresh-token",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
            TokenType = "Bearer",
            Scope = "read"
        };

        var tokenStore = new MemoryTokenStore();
        await tokenStore.StoreTokenAsync(clientId, expiredToken);

        var oauthService = new Mock<IOAuthService>();
        oauthService.Setup(s => s.RefreshTokenAsync(expiredToken.RefreshToken, It.IsAny<CancellationToken>()))
            .Returns(async () =>
            {
                await refreshGate.Task;
                return refreshResponse;
            });

        var tokenManager = new TokenManager(tokenStore, oauthService.Object, new TokenRefreshCoordinator());

        var refreshTask = tokenManager.GetValidAccessTokenAsync(clientId);

        await Task.Delay(50);
        await tokenManager.StoreTokenAsync(clientId, reauthorizedToken);
        refreshGate.SetResult(true);

        var accessToken = await refreshTask;
        var storedToken = await tokenStore.GetTokenAsync(clientId);

        Assert.That(accessToken, Is.EqualTo("reauthorized-access"));
        Assert.That(storedToken!.AccessToken, Is.EqualTo("reauthorized-access"));
        Assert.That(storedToken.RefreshToken, Is.EqualTo("reauthorized-refresh"));
    }

    [Test]
    public async Task GetValidAccessTokenAsync_WhenOneWaiterCancels_DoesNotCancelSharedRefreshForOtherWaiters()
    {
        const string clientId = "test-client";
        var expiredToken = CreateToken(expiresAt: DateTimeOffset.UtcNow.AddHours(-1));
        var refreshStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var refreshGate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var refreshResponse = new RefreshTokenResponse
        {
            AccessToken = "shared-access",
            RefreshToken = "shared-refresh",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds(),
            TokenType = "Bearer",
            Scope = "read"
        };

        var tokenStore = new MemoryTokenStore();
        await tokenStore.StoreTokenAsync(clientId, expiredToken);

        var oauthService = new Mock<IOAuthService>();
        oauthService.Setup(s => s.RefreshTokenAsync(expiredToken.RefreshToken, It.IsAny<CancellationToken>()))
            .Returns(async () =>
            {
                refreshStarted.TrySetResult(true);
                await refreshGate.Task;
                return refreshResponse;
            });

        var tokenManager = new TokenManager(tokenStore, oauthService.Object, new TokenRefreshCoordinator());

        using var cts = new CancellationTokenSource();
        var firstWaiter = tokenManager.GetValidAccessTokenAsync(clientId, cts.Token);
        await refreshStarted.Task;
        var secondWaiter = tokenManager.GetValidAccessTokenAsync(clientId, CancellationToken.None);

        await cts.CancelAsync();
        Assert.ThrowsAsync<TaskCanceledException>(async () => await firstWaiter);

        refreshGate.SetResult(true);
        var secondToken = await secondWaiter;

        Assert.That(secondToken, Is.EqualTo("shared-access"));
        oauthService.Verify(
            s => s.RefreshTokenAsync(expiredToken.RefreshToken, It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
