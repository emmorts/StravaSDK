using StravaSDK.Clients;

namespace StravaSDK.Tests.Clients;

[TestFixture]
public class RateLimitStateTests
{
    [Test]
    public void UpdateFromHeaders_WithValidHeaders_ParsesLimitsAndUsage()
    {
        var state = new RateLimitState();
        using var response = new HttpResponseMessage();
        response.Headers.Add("X-RateLimit-Limit", "100,1000");
        response.Headers.Add("X-RateLimit-Usage", "45,850");

        state.UpdateFromHeaders(response.Headers);

        var info = state.GetCurrentInfo();
        Assert.That(info, Is.Not.Null);
        Assert.That(info!.FifteenMinuteLimit, Is.EqualTo(100));
        Assert.That(info.FifteenMinuteUsage, Is.EqualTo(45));
        Assert.That(info.DailyLimit, Is.EqualTo(1000));
        Assert.That(info.DailyUsage, Is.EqualTo(850));
    }

    [Test]
    public void UpdateFromHeaders_WithMalformedHeaders_LeavesStateUnchanged()
    {
        var state = new RateLimitState();
        using var response = new HttpResponseMessage();
        response.Headers.Add("X-RateLimit-Limit", "not-a-number");

        state.UpdateFromHeaders(response.Headers);

        Assert.That(state.GetCurrentInfo(), Is.Null);
    }

    [Test]
    public void UpdateFromHeaders_WithMissingHeaders_LeavesStateUnchanged()
    {
        var state = new RateLimitState();
        using var response = new HttpResponseMessage();

        state.UpdateFromHeaders(response.Headers);

        Assert.That(state.GetCurrentInfo(), Is.Null);
    }

    [Test]
    public void IsNearLimit_WhenUsageAboveThreshold_ReturnsTrue()
    {
        var state = new RateLimitState();
        using var response = new HttpResponseMessage();
        response.Headers.Add("X-RateLimit-Limit", "100,1000");
        response.Headers.Add("X-RateLimit-Usage", "85,500");

        state.UpdateFromHeaders(response.Headers);

        Assert.That(state.IsNearLimit(), Is.True);
    }

    [Test]
    public void IsNearLimit_WhenDailyUsageAboveThreshold_ReturnsTrue()
    {
        var state = new RateLimitState();
        using var response = new HttpResponseMessage();
        response.Headers.Add("X-RateLimit-Limit", "100,1000");
        response.Headers.Add("X-RateLimit-Usage", "10,950");

        state.UpdateFromHeaders(response.Headers);

        Assert.That(state.IsNearLimit(), Is.True);
    }

    [Test]
    public void IsNearLimit_WhenUsageBelowThreshold_ReturnsFalse()
    {
        var state = new RateLimitState();
        using var response = new HttpResponseMessage();
        response.Headers.Add("X-RateLimit-Limit", "100,1000");
        response.Headers.Add("X-RateLimit-Usage", "10,100");

        state.UpdateFromHeaders(response.Headers);

        Assert.That(state.IsNearLimit(), Is.False);
    }

    [Test]
    public void IsNearLimit_WhenNoHeaders_ReturnsFalse()
    {
        var state = new RateLimitState();

        Assert.That(state.IsNearLimit(), Is.False);
    }
}
