using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StravaSDK;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK.Tests.Clients;

[TestFixture]
public class StravaResilienceDiTests
{
    [Test]
    public void AddStravaClientWithToken_RegistersResilienceServices()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddStravaClientWithToken(config =>
        {
            config.AccessToken = "test-token";
            config.RequestsPerFifteenMinutes = 100;
            config.RequestsPerDay = 1000;
        });

        var provider = services.BuildServiceProvider();

        Assert.That(provider.GetService<RateLimitState>(), Is.Not.Null);
        Assert.That(provider.GetService<StravaResilienceHandler>(), Is.Not.Null);

        using var scope = provider.CreateScope();
        Assert.That(scope.ServiceProvider.GetService<IStravaHttpClient>(), Is.Not.Null);
    }

    [Test]
    public void AddStravaClient_RegistersResilienceServices()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddStravaClient(config =>
        {
            config.ClientId = "test-client";
            config.ClientSecret = "test-secret";
        });

        var provider = services.BuildServiceProvider();

        Assert.That(provider.GetService<RateLimitState>(), Is.Not.Null);
        Assert.That(provider.GetService<StravaResilienceHandler>(), Is.Not.Null);

        using var scope = provider.CreateScope();
        Assert.That(scope.ServiceProvider.GetService<IStravaHttpClient>(), Is.Not.Null);
    }

    [Test]
    public void AddStravaClientWithToken_WithRetryPolicy_ConfiguresResilienceOptions()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddStravaClientWithToken(config =>
        {
            config.AccessToken = "test-token";
            config.WithRetryPolicy(maxRetryAttempts: 5, baseDelay: TimeSpan.FromSeconds(2), maxDelay: TimeSpan.FromSeconds(60));
        });

        var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<StravaResilienceOptions>();

        Assert.That(options.MaxRetryAttempts, Is.EqualTo(5));
        Assert.That(options.BaseDelay, Is.EqualTo(TimeSpan.FromSeconds(2)));
        Assert.That(options.MaxDelay, Is.EqualTo(TimeSpan.FromSeconds(60)));
        Assert.That(options.UseJitter, Is.True);
    }

    [Test]
    public void AddStravaClientWithToken_DisableRetries_ConfiguresResilienceOptions()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddStravaClientWithToken(config =>
        {
            config.AccessToken = "test-token";
            config.DisableRetries();
        });

        var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<StravaResilienceOptions>();

        Assert.That(options.MaxRetryAttempts, Is.EqualTo(0));
    }

    [Test]
    public void AddStravaClientWithToken_WithRetryPolicyAction_ConfiguresResilienceOptions()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddStravaClientWithToken(
            (config, _) =>
            {
                config.AccessToken = "test-token";
            },
            resilience =>
            {
                resilience.MaxRetryAttempts = 7;
                resilience.BaseDelay = TimeSpan.FromSeconds(3);
            });

        var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<StravaResilienceOptions>();

        Assert.That(options.MaxRetryAttempts, Is.EqualTo(7));
        Assert.That(options.BaseDelay, Is.EqualTo(TimeSpan.FromSeconds(3)));
    }
}
