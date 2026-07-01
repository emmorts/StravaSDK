using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using StravaSDK.Clients;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Configuration;

namespace StravaSDK.Tests.Clients;

[TestFixture]
public class StravaHttpClientTests
{
    private static StravaHttpClient CreateClient(HttpMessageHandler handler)
    {
        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://www.strava.com/api/v3/") };
        return new StravaHttpClient(httpClient, NullLogger<StravaHttpClient>.Instance);
    }

    [Test]
    public async Task GetAsync_WhenNotFound_ThrowsStravaNotFoundExceptionWithFaultMessage()
    {
        const string faultJson = """{"message":"Resource not found","errors":[]}""";
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound)
        {
            Content = new StringContent(faultJson, Encoding.UTF8, "application/json")
        });

        var client = CreateClient(handler);

        var ex = Assert.ThrowsAsync<StravaNotFoundException>(async () =>
            await client.GetAsync<object>("activities/999"));

        Assert.That(ex.Message, Is.EqualTo("Resource not found"));
        Assert.That(ex.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task GetAsync_WhenTooManyRequests_ThrowsStravaRateLimitExceededException()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.TooManyRequests)
        {
            Content = new StringContent("""{"message":"Rate limit exceeded"}""", Encoding.UTF8, "application/json")
        });

        var client = CreateClient(handler);

        var ex = Assert.ThrowsAsync<StravaRateLimitExceededException>(async () =>
            await client.GetAsync<object>("athlete/activities"));

        Assert.That(ex.IsClientSideThrottled, Is.False);
        Assert.That(ex.StatusCode, Is.EqualTo(HttpStatusCode.TooManyRequests));
    }

    [Test]
    public async Task GetAsync_WhenClientRateLimiterExceeded_ThrowsClientSideRateLimitException()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        });

        var client = CreateClient(handler);
        client.AddRateLimiter(requestsPerFifteenMinutes: 1, requestsPerDay: 100);

        await client.GetAsync<object>("athlete/activities");

        var ex = Assert.ThrowsAsync<StravaRateLimitExceededException>(async () =>
            await client.GetAsync<object>("athlete/activities"));

        Assert.That(ex.IsClientSideThrottled, Is.True);
    }

    [Test]
    public async Task DisposeAsync_DoesNotDisposeFactoryManagedHttpClient()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        });

        var httpClient = new HttpClient(handler);
        var client = new StravaHttpClient(httpClient, NullLogger<StravaHttpClient>.Instance);

        await client.DisposeAsync();

        Assert.DoesNotThrowAsync(async () => await httpClient.GetAsync("https://www.strava.com/api/v3/athlete"));
    }

    [Test]
    public async Task Factory_WiresRateLimiterFromConfiguration()
    {
        var config = new TokenStravaClientConfiguration
        {
            RequestsPerFifteenMinutes = 2,
            RequestsPerDay = 100
        };

        var client = StravaHttpClientFactory.Create(
            new HttpClient(new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            })),
            NullLogger<StravaHttpClient>.Instance,
            null,
            null,
            config);

        await client.GetAsync<object>("athlete/activities");
        await client.GetAsync<object>("athlete/activities");

        Assert.ThrowsAsync<StravaRateLimitExceededException>(async () =>
            await client.GetAsync<object>("athlete/activities"));
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }
}
