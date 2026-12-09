using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Clients.Exceptions;
using StravaSDK.TokenManagement;

namespace StravaSDK.Tests.Clients;

[TestFixture]
public class StravaHttpClientTests
{
    private static StravaHttpClient CreateClient(HttpMessageHandler handler, StravaClientOptions? options = null)
    {
        var httpClient = new HttpClient(handler);
        return new StravaHttpClient(httpClient, NullLogger<StravaHttpClient>.Instance, null, null, options);
    }

    [Test]
    public async Task GetAsync_WhenAuthorizationHeaderAlreadySet_DoesNotCallTokenManager()
    {
        var options = new StravaClientOptions
        {
            ClientId = "managed-client",
            ClientSecret = "secret"
        };

        var tokenManager = new Mock<ITokenManager>();
        var tokenStore = new Mock<ITokenStore>();

        var handler = new StubHandler(request =>
        {
            Assert.That(request.Headers.Authorization?.Parameter, Is.EqualTo("pre-set-token"));
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            };
        });

        var httpClient = new HttpClient(handler);
        httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "pre-set-token");

        var client = new StravaHttpClient(
            httpClient,
            NullLogger<StravaHttpClient>.Instance,
            tokenManager.Object,
            tokenStore.Object,
            options);

        await client.GetAsync<object>("athlete");

        tokenManager.Verify(
            m => m.GetValidAccessTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
        tokenStore.Verify(
            s => s.HasTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task GetAsync_WithOAuthOptions_UsesTokenManagerForAuthentication()
    {
        const string clientId = "managed-client";
        var options = new StravaClientOptions
        {
            ClientId = clientId,
            ClientSecret = "secret",
            AccessToken = "seeded-access",
            RefreshToken = "seeded-refresh",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(1)
        };

        var tokenStore = new MemoryTokenStore();
        await tokenStore.StoreTokenAsync(
            clientId,
            OAuthToken.FromConfiguration("managed-access", "managed-refresh", DateTimeOffset.UtcNow.AddHours(1)));

        var tokenManager = new Mock<ITokenManager>();
        tokenManager.Setup(m => m.GetValidAccessTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync("managed-access");

        string? capturedAuthorization = null;
        var handler = new StubHandler(request =>
        {
            capturedAuthorization = request.Headers.Authorization?.Parameter;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            };
        });

        var client = new StravaHttpClient(
            new HttpClient(handler),
            NullLogger<StravaHttpClient>.Instance,
            tokenManager.Object,
            tokenStore,
            options);

        await client.GetAsync<object>("athlete");

        Assert.That(capturedAuthorization, Is.EqualTo("managed-access"));
        tokenManager.Verify(
            m => m.GetValidAccessTokenAsync(clientId, It.IsAny<CancellationToken>()),
            Times.Once);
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

        Assert.That(ex!.Message, Is.EqualTo("Resource not found"));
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

        Assert.That(ex!.IsClientSideThrottled, Is.False);
        Assert.That(ex.StatusCode, Is.EqualTo(HttpStatusCode.TooManyRequests));
    }

    [Test]
    public async Task GetAsync_WhenClientRateLimiterExceeded_ThrowsClientSideRateLimitException()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        });

        var options = new StravaClientOptions();
        options.RateLimit.RequestsPerFifteenMinutes = 1;
        options.RateLimit.RequestsPerDay = 100;

        var client = CreateClient(handler, options);

        await client.GetAsync<object>("athlete/activities");

        var ex = Assert.ThrowsAsync<StravaRateLimitExceededException>(async () =>
            await client.GetAsync<object>("athlete/activities"));

        Assert.That(ex!.IsClientSideThrottled, Is.True);
    }

    [Test]
    public async Task GetAsync_WhenRateLimitingDisabled_DoesNotThrottleLocally()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        });

        var options = new StravaClientOptions();
        options.RateLimit.Enabled = false;
        options.RateLimit.RequestsPerFifteenMinutes = 0;

        var client = CreateClient(handler, options);

        await client.GetAsync<object>("athlete/activities");
        await client.GetAsync<object>("athlete/activities");
        Assert.Pass();
    }

    [Test]
    public async Task GetStringAsync_ReturnsRawBodyWithoutJsonDeserialization()
    {
        const string gpxXml = "<?xml version=\"1.0\"?><gpx><trk /></gpx>";
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(gpxXml, Encoding.UTF8, "application/gpx+xml")
        });

        var client = CreateClient(handler);

        var result = await client.GetStringAsync("routes/123/export_gpx");

        Assert.That(result, Is.EqualTo(gpxXml));
    }

    [Test]
    public async Task GetAsync_WhenActivityListHasUnparseableField_RecoversRemainingActivities()
    {
        const string activitiesJson = """
            [
              {
                "id": 1,
                "type": "Run",
                "sport_type": "Run",
                "name": "Broken activity",
                "suffer_score": "not-a-number"
              },
              {
                "id": 2,
                "type": "Ride",
                "sport_type": "Ride",
                "name": "Good activity",
                "distance": 1000
              }
            ]
            """;

        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(activitiesJson, Encoding.UTF8, "application/json")
        });

        var client = CreateClient(handler);

        var activities = await client.GetAsync<IList<SummaryActivity>>("athlete/activities");

        Assert.That(activities, Is.Not.Null);
        Assert.That(activities!, Has.Count.EqualTo(2));
        Assert.That(activities[0].Name, Is.EqualTo("Broken activity"));
        Assert.That(activities[0].SufferScore, Is.Null);
        Assert.That(activities[1].Name, Is.EqualTo("Good activity"));
        Assert.That(activities[1].Distance, Is.EqualTo(1000));
    }

    [Test]
    public async Task DisposeAsync_DoesNotDisposeCallerSuppliedHttpClient()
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
    public async Task WithAuthContext_ExplicitTokenAndTokenKey_DoNotMutateParentOrSharedDefaults()
    {
        var tokensSent = new List<string?>();
        var httpClient = new HttpClient(new StubHandler(request =>
        {
            tokensSent.Add(request.Headers.Authorization?.Parameter);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            };
        }));

        var tokenManager = new Mock<ITokenManager>();
        tokenManager.Setup(m => m.GetValidAccessTokenAsync("athlete:2", It.IsAny<CancellationToken>()))
            .ReturnsAsync("keyed-token");

        var options = new StravaClientOptions { AccessToken = "parent-token" };
        var parent = new StravaHttpClient(httpClient, NullLogger<StravaHttpClient>.Instance, tokenManager.Object, null, options);
        var explicitChild = parent.WithAuthContext(new StravaAuthContext(ExplicitAccessToken: "explicit-token"));
        var keyedChild = parent.WithAuthContext(new StravaAuthContext(TokenKey: "athlete:2"));

        await explicitChild.GetAsync<object>("athlete");
        await keyedChild.GetAsync<object>("athlete");
        await parent.GetAsync<object>("athlete");

        Assert.That(tokensSent, Is.EqualTo(new[] { "explicit-token", "keyed-token", "parent-token" }));
        Assert.That(httpClient.DefaultRequestHeaders.Authorization, Is.Null);

        await explicitChild.DisposeAsync();
        await parent.GetAsync<object>("athlete");
    }

    [Test]
    public async Task GetAsync_WithOAuthOptions_ConsultsTokenManagerOnEveryRequest()
    {
        const string clientId = "managed-client";
        var options = new StravaClientOptions
        {
            ClientId = clientId,
            ClientSecret = "secret"
        };

        var tokenManager = new Mock<ITokenManager>();
        tokenManager.SetupSequence(m => m.GetValidAccessTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync("token-1")
            .ReturnsAsync("token-2");

        var tokens = new List<string?>();
        var handler = new StubHandler(request =>
        {
            tokens.Add(request.Headers.Authorization?.Parameter);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            };
        });

        var client = new StravaHttpClient(
            new HttpClient(handler),
            NullLogger<StravaHttpClient>.Instance,
            tokenManager.Object,
            null,
            options);

        await client.GetAsync<object>("athlete");
        await client.GetAsync<object>("athlete");

        Assert.That(tokens, Is.EqualTo(new[] { "token-1", "token-2" }));
        tokenManager.Verify(
            m => m.GetValidAccessTokenAsync(clientId, It.IsAny<CancellationToken>()),
            Times.Exactly(2));
    }

    [Test]
    public void GetAsync_WithForeignAbsoluteUrl_ThrowsArgumentException()
    {
        var client = CreateClient(new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)));

        Assert.ThrowsAsync<ArgumentException>(() =>
            client.GetAsync<object>("https://attacker.example/athlete"));
    }

    [Test]
    public async Task PostAsync_WithEmptyResponseBody_ReturnsDefault()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(string.Empty, Encoding.UTF8, "application/json")
        });
        var client = CreateClient(handler);

        var result = await client.PostAsync<object>("activities", new StringContent(string.Empty));

        Assert.That(result, Is.Null);
    }

    [Test]
    public async Task GetAsync_WithCustomApiBaseUrl_UsesConfiguredBase()
    {
        var options = new StravaClientOptions
        {
            AccessToken = "token",
            ApiBaseUrl = "https://api-v3.strava.com"
        };
        Uri? requestedUri = null;

        var handler = new StubHandler(request =>
        {
            requestedUri = request.RequestUri;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            };
        });

        var client = CreateClient(handler, options);

        await client.GetAsync<object>("athlete");

        Assert.That(requestedUri, Is.EqualTo(new Uri("https://api-v3.strava.com/athlete")));
    }

    [Test]
    public async Task DisposeAndDisposeAsync_CalledMultipleTimes_IsIdempotent()
    {
        var options = new StravaClientOptions();
        options.RateLimit.RequestsPerFifteenMinutes = 10;
        options.RateLimit.RequestsPerDay = 100;

        var client = CreateClient(new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)), options);

        client.Dispose();
        client.Dispose();
        await client.DisposeAsync();
        await client.DisposeAsync();
        Assert.Pass();
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }
}
