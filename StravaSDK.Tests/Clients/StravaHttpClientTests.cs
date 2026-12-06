using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Configuration;
using StravaSDK.TokenManagement;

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
    public async Task GetAsync_WithManagedConfiguration_SyncsConfigurationFromStore()
    {
        const string clientId = "managed-client";
        var config = new ManagedStravaClientConfiguration
        {
            ClientId = clientId,
            ClientSecret = "secret",
            AccessToken = "stale-config-access",
            RefreshToken = "stale-config-refresh",
            ExpiresAt = 1
        };

        var tokenStore = new MemoryTokenStore();
        await tokenStore.StoreTokenAsync(
            clientId,
            OAuthToken.FromConfiguration(
                "store-access",
                "store-refresh",
                DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds()));

        var tokenManager = new Mock<ITokenManager>();
        tokenManager.Setup(m => m.GetValidAccessTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync("store-access");

        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        });

        var client = new StravaHttpClient(
            new HttpClient(handler) { BaseAddress = new Uri("https://www.strava.com/api/v3/") },
            NullLogger<StravaHttpClient>.Instance,
            tokenManager.Object,
            tokenStore,
            config);

        await client.GetAsync<object>("athlete");

        Assert.That(config.AccessToken, Is.EqualTo("store-access"));
        Assert.That(config.RefreshToken, Is.EqualTo("store-refresh"));
        Assert.That(config.ExpiresAt, Is.GreaterThan(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 60));
    }

    [Test]
    public async Task GetAsync_WhenAuthorizationHeaderAlreadySet_DoesNotCallTokenManager()
    {
        const string clientId = "managed-client";
        var config = new ManagedStravaClientConfiguration
        {
            ClientId = clientId,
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

        var httpClient = new HttpClient(handler) { BaseAddress = new Uri("https://www.strava.com/api/v3/") };
        httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "pre-set-token");

        var client = new StravaHttpClient(
            httpClient,
            NullLogger<StravaHttpClient>.Instance,
            tokenManager.Object,
            tokenStore.Object,
            config);

        await client.GetAsync<object>("athlete");

        tokenManager.Verify(
            m => m.GetValidAccessTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
        tokenStore.Verify(
            s => s.HasTokenAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Test]
    public async Task GetAsync_WithManagedConfiguration_UsesTokenManagerForAuthentication()
    {
        const string clientId = "managed-client";
        var config = new ManagedStravaClientConfiguration
        {
            ClientId = clientId,
            ClientSecret = "secret",
            AccessToken = "seeded-access",
            RefreshToken = "seeded-refresh",
            ExpiresAt = DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds()
        };

        var tokenStore = new MemoryTokenStore();
        await tokenStore.StoreTokenAsync(
            clientId,
            OAuthToken.FromConfiguration("managed-access", "managed-refresh", DateTimeOffset.UtcNow.AddHours(1).ToUnixTimeSeconds()));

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
            new HttpClient(handler) { BaseAddress = new Uri("https://www.strava.com/api/v3/") },
            NullLogger<StravaHttpClient>.Instance,
            tokenManager.Object,
            tokenStore,
            config);

        await client.GetAsync<object>("athlete");

        Assert.That(capturedAuthorization, Is.EqualTo("managed-access"));
        tokenManager.Verify(
            m => m.GetValidAccessTokenAsync(clientId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public async Task RefreshTokenAsync_WithManagedConfiguration_DelegatesToTokenManager()
    {
        const string clientId = "managed-client";
        var config = new ManagedStravaClientConfiguration
        {
            ClientId = clientId,
            ClientSecret = "secret"
        };

        var tokenManager = new Mock<ITokenManager>();
        tokenManager.Setup(m => m.RefreshTokenAsync(clientId, It.IsAny<CancellationToken>()))
            .ReturnsAsync("refreshed-access");

        var client = new StravaHttpClient(
            new HttpClient(new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)))
            {
                BaseAddress = new Uri("https://www.strava.com/api/v3/")
            },
            NullLogger<StravaHttpClient>.Instance,
            tokenManager.Object,
            null,
            config);

        var accessToken = await client.RefreshTokenAsync();

        Assert.That(accessToken, Is.EqualTo("refreshed-access"));
        tokenManager.Verify(
            m => m.RefreshTokenAsync(clientId, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Test]
    public void RefreshTokenAsync_WithTokenConfigurationWithoutManager_ThrowsInvalidOperationException()
    {
        var config = new TokenStravaClientConfiguration
        {
            ClientId = "client",
            ClientSecret = "secret",
            RefreshToken = "refresh",
            AccessToken = "access"
        };

        var client = new StravaHttpClient(
            new HttpClient(new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)))
            {
                BaseAddress = new Uri("https://www.strava.com/api/v3/")
            },
            NullLogger<StravaHttpClient>.Instance,
            null,
            null,
            config);

        Assert.ThrowsAsync<InvalidOperationException>(async () => await client.RefreshTokenAsync());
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

    [Test]
    public async Task SetAccessToken_AppliesPerRequestWithoutMutatingSharedDefaults()
    {
        string? requestToken = null;
        var httpClient = new HttpClient(new StubHandler(request =>
        {
            requestToken = request.Headers.Authorization?.Parameter;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{}", Encoding.UTF8, "application/json")
            };
        }));
        var client = new StravaHttpClient(httpClient, NullLogger<StravaHttpClient>.Instance);

        client.SetAccessToken("explicit-token");
        await client.GetAsync<object>("athlete");

        Assert.That(requestToken, Is.EqualTo("explicit-token"));
        Assert.That(httpClient.DefaultRequestHeaders.Authorization, Is.Null);
    }

    [Test]
    public async Task GetAsync_WithManagedConfiguration_ConsultsTokenManagerOnEveryRequest()
    {
        const string clientId = "managed-client";
        var config = new ManagedStravaClientConfiguration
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
            config);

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
        var config = new TokenStravaClientConfiguration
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

        var client = new StravaHttpClient(
            new HttpClient(handler),
            NullLogger<StravaHttpClient>.Instance,
            null,
            config);

        await client.GetAsync<object>("athlete");

        Assert.That(requestedUri, Is.EqualTo(new Uri("https://api-v3.strava.com/athlete")));
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }
}
