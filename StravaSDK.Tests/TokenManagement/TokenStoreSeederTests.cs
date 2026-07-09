using StravaSDK.Configuration;
using StravaSDK.TokenManagement;

namespace StravaSDK.Tests.TokenManagement;

[TestFixture]
public class TokenStoreSeederTests
{
    [Test]
    public async Task EnsureSeededAsync_WhenExpiresAtMissing_SeedsAsExpired()
    {
        var config = new ManagedStravaClientConfiguration
        {
            ClientId = "test-client",
            ClientSecret = "test-secret",
            AccessToken = "access-token",
            RefreshToken = "refresh-token"
        };

        var tokenStore = new MemoryTokenStore();

        await TokenStoreSeeder.EnsureSeededAsync(config, tokenStore);

        var token = await tokenStore.GetTokenAsync("test-client");

        Assert.That(token, Is.Not.Null);
        Assert.That(token!.IsExpired, Is.True);
        Assert.That(token.AccessToken, Is.EqualTo("access-token"));
        Assert.That(token.RefreshToken, Is.EqualTo("refresh-token"));
    }
}
