using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK.Tests.Clients;

[TestFixture]
public class StravaResilienceBuilderTests
{
    [Test]
    public void WithRetryPolicy_OnConfiguration_SetsResilienceOptions()
    {
        var config = new TokenStravaClientConfiguration
        {
            AccessToken = "test-token"
        };

        config.WithRetryPolicy(maxRetryAttempts: 5, baseDelay: TimeSpan.FromSeconds(2), maxDelay: TimeSpan.FromSeconds(60));

        Assert.That(config.ResilienceOptions.MaxRetryAttempts, Is.EqualTo(5));
        Assert.That(config.ResilienceOptions.BaseDelay, Is.EqualTo(TimeSpan.FromSeconds(2)));
        Assert.That(config.ResilienceOptions.MaxDelay, Is.EqualTo(TimeSpan.FromSeconds(60)));
        Assert.That(config.ResilienceOptions.UseJitter, Is.True);
    }

    [Test]
    public void DisableRetries_OnConfiguration_SetsZeroAttempts()
    {
        var config = new TokenStravaClientConfiguration
        {
            AccessToken = "test-token"
        };

        config.DisableRetries();

        Assert.That(config.ResilienceOptions.MaxRetryAttempts, Is.EqualTo(0));
    }

    [Test]
    public void WithRetryPolicy_OnConfiguration_ReturnsSameInstance()
    {
        var config = new TokenStravaClientConfiguration
        {
            AccessToken = "test-token"
        };

        var result = config.WithRetryPolicy(maxRetryAttempts: 2);

        Assert.That(ReferenceEquals(result, config), Is.True);
    }

    [Test]
    public void WithRetryPolicy_OnBuilder_SetsResilienceOptions()
    {
        var builder = new StravaClientConfigurationBuilder<TokenStravaClientConfiguration>();

        builder
            .WithAccessToken("test-token")
            .WithRetryPolicy(maxRetryAttempts: 7, baseDelay: TimeSpan.FromSeconds(3), maxDelay: TimeSpan.FromSeconds(90));

        var config = builder.Build();

        Assert.That(config.ResilienceOptions.MaxRetryAttempts, Is.EqualTo(7));
        Assert.That(config.ResilienceOptions.BaseDelay, Is.EqualTo(TimeSpan.FromSeconds(3)));
        Assert.That(config.ResilienceOptions.MaxDelay, Is.EqualTo(TimeSpan.FromSeconds(90)));
    }

    [Test]
    public void DisableRetries_OnBuilder_SetsZeroAttempts()
    {
        var builder = new StravaClientConfigurationBuilder<TokenStravaClientConfiguration>();

        builder
            .WithAccessToken("test-token")
            .DisableRetries();

        var config = builder.Build();

        Assert.That(config.ResilienceOptions.MaxRetryAttempts, Is.EqualTo(0));
    }

    [Test]
    public void ManagedConfiguration_HasDefaultResilienceOptions()
    {
        var config = new ManagedStravaClientConfiguration();

        Assert.That(config.ResilienceOptions, Is.Not.Null);
        Assert.That(config.ResilienceOptions.MaxRetryAttempts, Is.EqualTo(3));
        Assert.That(config.ResilienceOptions.BaseDelay, Is.EqualTo(TimeSpan.FromSeconds(1)));
    }

    [Test]
    public void OAuth2Configuration_HasDefaultResilienceOptions()
    {
        var config = new OAuth2StravaClientConfiguration();

        Assert.That(config.ResilienceOptions, Is.Not.Null);
        Assert.That(config.ResilienceOptions.MaxRetryAttempts, Is.EqualTo(3));
    }
}