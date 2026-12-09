using System.Net;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StravaSDK.Activities;
using StravaSDK.Clients;
using StravaSDK.TokenManagement;

namespace StravaSDK.Tests.TokenManagement;

[TestFixture]
public class TokenManagementDiTests
{
    [Test]
    public void AddStrava_RegistersSingletonClientAndTokenManagementServices()
    {
        var services = new ServiceCollection();
        services.AddStrava(options =>
        {
            options.ClientId = "test-client";
            options.ClientSecret = "test-secret";
            options.AccessToken = "access-token";
            options.RefreshToken = "refresh-token";
            options.ExpiresAt = DateTimeOffset.UtcNow.AddHours(1);
        });

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        Assert.That(provider.GetService<TokenRefreshCoordinator>(), Is.Not.Null);
        Assert.That(provider.GetService<ITokenStore>(), Is.Not.Null);
        Assert.That(provider.GetService<ITokenManager>(), Is.Not.Null);
        Assert.That(provider.GetService<IStravaHttpClient>(), Is.Not.Null);

        using var scope1 = provider.CreateScope();
        using var scope2 = provider.CreateScope();
        Assert.That(scope1.ServiceProvider.GetRequiredService<IStravaClient>(), Is.SameAs(
            scope2.ServiceProvider.GetRequiredService<IStravaClient>()));
        Assert.That(scope1.ServiceProvider.GetRequiredService<IActivityService>(), Is.SameAs(
            provider.GetRequiredService<IStravaClient>().Activities));
    }

    [Test]
    public async Task AddStrava_SeedsTokenStoreOnFirstRequest()
    {
        var services = new ServiceCollection();
        services.AddStrava(options =>
        {
            options.ClientId = "test-client";
            options.ClientSecret = "test-secret";
            options.AccessToken = "seeded-access";
            options.RefreshToken = "seeded-refresh";
            options.ExpiresAt = DateTimeOffset.UtcNow.AddHours(1);
        }).HttpClientBuilder.ConfigurePrimaryHttpMessageHandler(() => new StubHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            }));

        using var provider = services.BuildServiceProvider();
        var tokenStore = provider.GetRequiredService<ITokenStore>();

        Assert.That(await tokenStore.HasTokenAsync("test-client"), Is.False);

        var strava = provider.GetRequiredService<IStravaClient>();
        await strava.Athletes.GetAuthenticatedAsync();

        Assert.That(await tokenStore.HasTokenAsync("test-client"), Is.True);
        var storedToken = await tokenStore.GetTokenAsync("test-client");
        Assert.That(storedToken!.AccessToken, Is.EqualTo("seeded-access"));
        Assert.That(storedToken.RefreshToken, Is.EqualTo("seeded-refresh"));
    }

    [Test]
    public async Task UseTokenStore_WithScopedLifetime_CreatesFreshScopePerOperation()
    {
        var services = new ServiceCollection();
        services.AddScoped<ScopedDependency>();
        services.AddStrava(options =>
        {
            options.ClientId = "test-client";
            options.ClientSecret = "test-secret";
        }).UseTokenStore<ScopedTokenStore>(ServiceLifetime.Scoped);

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        var tokenManager = provider.GetRequiredService<ITokenManager>();
        await tokenManager.StoreTokenAsync("k1", OAuthToken.FromConfiguration("a1", "r1", DateTimeOffset.UtcNow.AddHours(1)));
        var first = await tokenManager.GetValidAccessTokenAsync("k1");

        Assert.That(first, Is.EqualTo("a1"));
        Assert.That(ScopedTokenStore.ObservedDependencyIds, Has.Count.EqualTo(2));
        Assert.That(ScopedTokenStore.ObservedDependencyIds[0], Is.Not.EqualTo(ScopedTokenStore.ObservedDependencyIds[1]));
    }

    [Test]
    public void AddStrava_WithConfigurationSection_BindsOptions()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Strava:ClientId"] = "cfg-client",
                ["Strava:ClientSecret"] = "cfg-secret",
                ["Strava:RedirectUri"] = "https://app.example/cb",
                ["Strava:RateLimit:RequestsPerFifteenMinutes"] = "50",
                ["Strava:Resilience:MaxRetryAttempts"] = "5"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddStrava(configuration.GetSection("Strava"));

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<StravaClientOptions>();

        Assert.That(options.ClientId, Is.EqualTo("cfg-client"));
        Assert.That(options.ClientSecret, Is.EqualTo("cfg-secret"));
        Assert.That(options.RedirectUri, Is.EqualTo("https://app.example/cb"));
        Assert.That(options.RateLimit.RequestsPerFifteenMinutes, Is.EqualTo(50));
        Assert.That(options.Resilience.MaxRetryAttempts, Is.EqualTo(5));
    }

    private sealed class ScopedDependency
    {
        public Guid Id { get; } = Guid.NewGuid();
    }

    private sealed class ScopedTokenStore(ScopedDependency dependency) : ITokenStore
    {
        private static readonly Dictionary<string, OAuthToken> SharedStorage = new();
        public static List<Guid> ObservedDependencyIds { get; } = [];

        public Task StoreTokenAsync(string key, OAuthToken token, CancellationToken cancellationToken = default)
        {
            ObservedDependencyIds.Add(dependency.Id);
            SharedStorage[key] = token;
            return Task.CompletedTask;
        }

        public Task<OAuthToken?> GetTokenAsync(string key, CancellationToken cancellationToken = default)
        {
            ObservedDependencyIds.Add(dependency.Id);
            return Task.FromResult(SharedStorage.GetValueOrDefault(key));
        }

        public Task RemoveTokenAsync(string key, CancellationToken cancellationToken = default)
        {
            ObservedDependencyIds.Add(dependency.Id);
            SharedStorage.Remove(key);
            return Task.CompletedTask;
        }

        public Task<bool> HasTokenAsync(string key, CancellationToken cancellationToken = default)
        {
            ObservedDependencyIds.Add(dependency.Id);
            return Task.FromResult(SharedStorage.ContainsKey(key));
        }
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }
}
