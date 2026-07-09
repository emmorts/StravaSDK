using System.Net;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using StravaSDK;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.TokenManagement;

namespace StravaSDK.Tests.TokenManagement;

[TestFixture]
public class TokenManagementDiTests
{
    [Test]
    public void AddStravaClientWithTokenRefresh_RegistersTokenManagementServices()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddStravaClientWithTokenRefresh(config =>
        {
            config.ClientId = "test-client";
            config.ClientSecret = "test-secret";
            config.AccessToken = "access-token";
            config.RefreshToken = "refresh-token";
            config.ExpiresAt = (int)DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds();
        });

        var provider = services.BuildServiceProvider();

        Assert.That(provider.GetService<TokenRefreshCoordinator>(), Is.Not.Null);
        Assert.That(provider.GetService<ITokenStore>(), Is.Not.Null);

        using var scope = provider.CreateScope();
        Assert.That(scope.ServiceProvider.GetService<ITokenManager>(), Is.Not.Null);
        Assert.That(scope.ServiceProvider.GetService<IStravaHttpClient>(), Is.Not.Null);
    }

    [Test]
    public async Task AddStravaClientWithTokenRefresh_SeedsTokenStoreOnFirstRequest()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddStravaClientWithTokenRefresh(config =>
        {
            config.ClientId = "test-client";
            config.ClientSecret = "test-secret";
            config.AccessToken = "seeded-access";
            config.RefreshToken = "seeded-refresh";
            config.ExpiresAt = (int)DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds();
        });

        var provider = services.BuildServiceProvider();
        var tokenStore = provider.GetRequiredService<ITokenStore>();

        Assert.That(await tokenStore.HasTokenAsync("test-client"), Is.False);

        using var scope = provider.CreateScope();
        var httpClient = scope.ServiceProvider.GetRequiredService<IStravaHttpClient>();

        try
        {
            await httpClient.GetAsync<object>("athlete");
        }
        catch (Exception)
        {
            // Network or auth failures are expected; seeding happens before the request is sent.
        }

        Assert.That(await tokenStore.HasTokenAsync("test-client"), Is.True);
        var storedToken = await tokenStore.GetTokenAsync("test-client");
        Assert.That(storedToken!.AccessToken, Is.EqualTo("seeded-access"));
        Assert.That(storedToken.RefreshToken, Is.EqualTo("seeded-refresh"));
    }

    [Test]
    public void AddStravaClientWithToken_DoesNotRegisterTokenManager()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddStravaClientWithToken(config =>
        {
            config.AccessToken = "test-token";
        });

        var provider = services.BuildServiceProvider();

        using var scope = provider.CreateScope();
        Assert.That(scope.ServiceProvider.GetService<ITokenManager>(), Is.Null);
    }

    [Test]
    public void TokenRefreshCoordinator_IsSingletonAcrossScopes()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddStravaClient(config =>
        {
            config.ClientId = "test-client";
            config.ClientSecret = "test-secret";
        });

        var provider = services.BuildServiceProvider();
        var rootCoordinator = provider.GetRequiredService<TokenRefreshCoordinator>();

        using var scope1 = provider.CreateScope();
        using var scope2 = provider.CreateScope();

        Assert.That(scope1.ServiceProvider.GetRequiredService<ITokenManager>(), Is.Not.SameAs(
            scope2.ServiceProvider.GetRequiredService<ITokenManager>()));
        Assert.That(provider.GetRequiredService<TokenRefreshCoordinator>(), Is.SameAs(rootCoordinator));
    }
}
