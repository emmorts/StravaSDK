using Moq;
using StravaSDK.TokenManagement;

namespace StravaSDK.Tests.TokenManagement;

[TestFixture]
public class TokenStoreSeederTests
{
    [Test]
    public async Task EnsureSeededAsync_WhenRefreshCredentialsMissing_DoesNotQueryTokenStore()
    {
        var options = new StravaClientOptions
        {
            ClientId = "test-client",
            ClientSecret = "test-secret"
        };

        var tokenStore = new Mock<ITokenStore>();

        await TokenStoreSeeder.EnsureSeededAsync(options, tokenStore.Object);

        tokenStore.Verify(
            s => s.HasTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
        tokenStore.Verify(
            s => s.StoreTokenAsync(It.IsAny<string>(), It.IsAny<OAuthToken>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task EnsureSeededAsync_WhenExpiresAtMissing_SeedsAsExpired()
    {
        var options = new StravaClientOptions
        {
            ClientId = "test-client",
            ClientSecret = "test-secret",
            AccessToken = "access-token",
            RefreshToken = "refresh-token"
        };

        var tokenStore = new MemoryTokenStore();

        await TokenStoreSeeder.EnsureSeededAsync(options, tokenStore);

        var token = await tokenStore.GetTokenAsync("test-client");

        Assert.That(token, Is.Not.Null);
        Assert.That(token!.IsExpired, Is.True);
        Assert.That(token.AccessToken, Is.EqualTo("access-token"));
        Assert.That(token.RefreshToken, Is.EqualTo("refresh-token"));
    }

    [Test]
    public async Task EnsureSeededAsync_WithDefaultTokenKey_SeedsUnderCustomKey()
    {
        var options = new StravaClientOptions
        {
            ClientId = "test-client",
            ClientSecret = "test-secret",
            DefaultTokenKey = "athlete:42",
            AccessToken = "access-token",
            RefreshToken = "refresh-token",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(1)
        };

        var tokenStore = new MemoryTokenStore();

        await TokenStoreSeeder.EnsureSeededAsync(options, tokenStore);

        Assert.That(await tokenStore.HasTokenAsync("athlete:42"), Is.True);
        Assert.That(await tokenStore.HasTokenAsync("test-client"), Is.False);
    }
}
