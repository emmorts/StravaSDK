using Moq;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Common;
using StravaSDK.OAuth;
using StravaSDK.TokenManagement;

namespace StravaSDK.Tests.TokenManagement;

[TestFixture]
public class TokenManagerTests
{
    [Test]
    public async Task GetValidAccessTokenAsync_WhenRefreshTokenIsInvalid_WrapsInTokenRefreshException()
    {
        const string clientId = "test-client";
        var expiredToken = new OAuthToken
        {
            AccessToken = "expired",
            RefreshToken = "old-app-refresh-token",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(-1).ToUnixTimeSeconds(),
            TokenType = "Bearer"
        };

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

        var tokenManager = new TokenManager(tokenStore.Object, oauthService.Object);

        var ex = Assert.ThrowsAsync<TokenRefreshException>(async () =>
            await tokenManager.GetValidAccessTokenAsync(clientId, CancellationToken.None));

        Assert.That(ex!.Message, Does.Contain("re-authorize"));
        Assert.That(ex.InnerException, Is.TypeOf<StravaBadRequestException>());
    }
}
