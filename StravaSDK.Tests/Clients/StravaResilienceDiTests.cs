using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StravaSDK.Clients;

namespace StravaSDK.Tests.Clients;

[TestFixture]
public class StravaResilienceDiTests
{
    [Test]
    public void AddStrava_RegistersResilienceServicesWithoutAddLogging()
    {
        var services = new ServiceCollection();
        services.AddStrava(options =>
        {
            options.AccessToken = "test-token";
            options.RateLimit.RequestsPerFifteenMinutes = 100;
            options.RateLimit.RequestsPerDay = 1000;
        });

        using var provider = services.BuildServiceProvider(new ServiceProviderOptions
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        });

        Assert.That(provider.GetService<RateLimitState>(), Is.Not.Null);
        Assert.That(provider.GetService<StravaResilienceHandler>(), Is.Not.Null);
        Assert.That(provider.GetService<IStravaHttpClient>(), Is.Not.Null);
        Assert.That(provider.GetService<IStravaClient>(), Is.Not.Null);
    }

    [Test]
    public void AddStrava_ConfiguresResilienceOptions()
    {
        var services = new ServiceCollection();
        services.AddStrava(options =>
        {
            options.AccessToken = "test-token";
            options.Resilience.MaxRetryAttempts = 5;
            options.Resilience.BaseDelay = TimeSpan.FromSeconds(2);
            options.Resilience.MaxDelay = TimeSpan.FromSeconds(60);
            options.Resilience.UseJitter = false;
        });

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<StravaResilienceOptions>();

        Assert.That(options.MaxRetryAttempts, Is.EqualTo(5));
        Assert.That(options.BaseDelay, Is.EqualTo(TimeSpan.FromSeconds(2)));
        Assert.That(options.MaxDelay, Is.EqualTo(TimeSpan.FromSeconds(60)));
        Assert.That(options.UseJitter, Is.False);
    }

    [Test]
    public void AddStrava_DisableRetries_ConfiguresZeroAttempts()
    {
        var services = new ServiceCollection();
        services.AddStrava(options =>
        {
            options.AccessToken = "test-token";
            options.Resilience.MaxRetryAttempts = 0;
        });

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<StravaResilienceOptions>();

        Assert.That(options.MaxRetryAttempts, Is.EqualTo(0));
    }

    [Test]
    public void AddStrava_RegistersIValidateOptionsForInvalidOptions()
    {
        var services = new ServiceCollection();
        services.AddStrava(options =>
        {
            options.ApiBaseUrl = "not-a-url";
        });

        using var provider = services.BuildServiceProvider();

        Assert.Throws<OptionsValidationException>(() =>
            _ = provider.GetRequiredService<IOptions<StravaClientOptions>>().Value);
    }
}
