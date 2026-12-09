using System.Net;
using System.Text;
using StravaSDK.Clients.Exceptions;
using StravaSDK.TokenManagement;

namespace StravaSDK.Tests;

[TestFixture]
public class StravaClientTests
{
    [Test]
    public void Constructor_WithBlankAccessToken_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => _ = new StravaClient(" "));
        Assert.Throws<ArgumentNullException>(() => _ = new StravaClient((string)null!));
    }

    [Test]
    public async Task StandaloneClient_WithAccessToken_SendsBearerHeaderWithoutDiOrLogging()
    {
        string? observedToken = null;
        var handler = new StubHandler(request =>
        {
            observedToken = request.Headers.Authorization?.Parameter;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"id":42,"firstname":"Ada","lastname":"Lovelace"}""", Encoding.UTF8, "application/json")
            };
        });

        using var httpClient = new HttpClient(handler);
        using var strava = new StravaClient(new StravaClientOptions
        {
            AccessToken = "standalone-token",
            HttpClient = httpClient
        });

        var athlete = await strava.Athletes.GetAuthenticatedAsync();

        Assert.That(observedToken, Is.EqualTo("standalone-token"));
        Assert.That(athlete.FirstName, Is.EqualTo("Ada"));
        Assert.That(athlete.LastName, Is.EqualTo("Lovelace"));
    }

    [Test]
    public async Task StandaloneClient_WithExpiredToken_RefreshesAutomatically()
    {
        var tokensSeen = new List<string?>();
        var handler = new StubHandler(request =>
        {
            if (request.RequestUri!.AbsolutePath.EndsWith("/oauth/token", StringComparison.Ordinal))
            {
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        $$"""{"token_type":"Bearer","access_token":"refreshed-access","refresh_token":"refreshed-refresh","expires_at":{{DateTimeOffset.UtcNow.AddHours(6).ToUnixTimeSeconds()}},"expires_in":21600,"scope":"read"}""",
                        Encoding.UTF8,
                        "application/json")
                };
            }

            tokensSeen.Add(request.Headers.Authorization?.Parameter);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"id":1,"firstname":"Grace"}""", Encoding.UTF8, "application/json")
            };
        });

        using var httpClient = new HttpClient(handler);
        var tokenStore = new MemoryTokenStore();
        using var strava = new StravaClient(new StravaClientOptions
        {
            ClientId = "client-1",
            ClientSecret = "secret-1",
            AccessToken = "expired-access",
            RefreshToken = "initial-refresh",
            ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(-10),
            HttpClient = httpClient,
            TokenStore = tokenStore
        });

        var athlete = await strava.Athletes.GetAuthenticatedAsync();
        var stored = await tokenStore.GetTokenAsync("client-1");

        Assert.That(athlete.FirstName, Is.EqualTo("Grace"));
        Assert.That(tokensSeen, Is.EqualTo(new[] { "refreshed-access" }));
        Assert.That(stored, Is.Not.Null);
        Assert.That(stored!.AccessToken, Is.EqualTo("refreshed-access"));
        Assert.That(stored.RefreshToken, Is.EqualTo("refreshed-refresh"));
    }

    [Test]
    public async Task WithTokenKey_SupportsMultiAthleteAutoRefreshWithoutMutatingParent()
    {
        var tokensUsed = new List<(string? Path, string? Token)>();
        var handler = new StubHandler(request =>
        {
            if (request.RequestUri!.AbsolutePath.EndsWith("/oauth/token", StringComparison.Ordinal))
            {
                var body = request.Content!.ReadAsStringAsync().GetAwaiter().GetResult();
                var newToken = body.Contains("refresh-2", StringComparison.Ordinal) ? "fresh-2" : "fresh-1";
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(
                        $$"""{"token_type":"Bearer","access_token":"{{newToken}}","refresh_token":"rotated","expires_at":{{DateTimeOffset.UtcNow.AddHours(6).ToUnixTimeSeconds()}},"expires_in":21600,"scope":"read"}""",
                        Encoding.UTF8,
                        "application/json")
                };
            }

            tokensUsed.Add((request.RequestUri.AbsolutePath, request.Headers.Authorization?.Parameter));
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"id":7,"firstname":"Athlete"}""", Encoding.UTF8, "application/json")
            };
        });

        using var httpClient = new HttpClient(handler);
        var tokenStore = new MemoryTokenStore();
        await tokenStore.StoreTokenAsync("athlete:1", OAuthToken.FromConfiguration("token-1", "refresh-1", DateTimeOffset.UtcNow.AddHours(1)));
        await tokenStore.StoreTokenAsync("athlete:2", OAuthToken.FromConfiguration("expired-2", "refresh-2", DateTimeOffset.UtcNow.AddMinutes(-5)));

        using var root = new StravaClient(new StravaClientOptions
        {
            ClientId = "app-client",
            ClientSecret = "app-secret",
            AccessToken = "root-token",
            HttpClient = httpClient,
            TokenStore = tokenStore
        });

        var athlete1Client = root.WithTokenKey("athlete:1");
        var athlete2Client = root.WithTokenKey("athlete:2");

        await athlete1Client.Athletes.GetAuthenticatedAsync();
        await athlete2Client.Athletes.GetAuthenticatedAsync();
        await root.Athletes.GetAuthenticatedAsync();

        Assert.That(tokensUsed.Select(x => x.Token), Is.EqualTo(new[] { "token-1", "fresh-2", "root-token" }));
    }

    [Test]
    public async Task WithAccessToken_SharesRateLimitBudgetAndParentSurvivesChildDisposal()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("""{"id":1}""", Encoding.UTF8, "application/json")
        });

        using var httpClient = new HttpClient(handler);
        var options = new StravaClientOptions
        {
            AccessToken = "parent-token",
            HttpClient = httpClient
        };
        options.RateLimit.RequestsPerFifteenMinutes = 2;
        options.RateLimit.RequestsPerDay = 100;

        using var parent = new StravaClient(options);
        using (var child = parent.WithAccessToken("child-token"))
        {
            await child.Athletes.GetAuthenticatedAsync();
        }

        // Parent still works after child is disposed and shares the 2-request window.
        await parent.Athletes.GetAuthenticatedAsync();

        var ex = Assert.ThrowsAsync<StravaRateLimitExceededException>(async () =>
            await parent.Athletes.GetAuthenticatedAsync());
        Assert.That(ex!.IsClientSideThrottled, Is.True);
    }

    [Test]
    public async Task WithTokenKey_OAuthExchangeCode_StoresUnderBoundKey()
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                $$"""{"access_token":"exchanged-access","refresh_token":"exchanged-refresh","expires_at":{{DateTimeOffset.UtcNow.AddHours(6).ToUnixTimeSeconds()}},"expires_in":21600,"scope":"activity:read"}""",
                Encoding.UTF8,
                "application/json")
        });

        using var httpClient = new HttpClient(handler);
        var tokenStore = new MemoryTokenStore();
        using var root = new StravaClient(new StravaClientOptions
        {
            ClientId = "app-client",
            ClientSecret = "app-secret",
            HttpClient = httpClient,
            TokenStore = tokenStore
        });

        var scoped = root.WithTokenKey("athlete:99");
        await scoped.OAuth.ExchangeCodeAsync("code-123");

        var stored = await tokenStore.GetTokenAsync("athlete:99");
        Assert.That(stored, Is.Not.Null);
        Assert.That(stored!.AccessToken, Is.EqualTo("exchanged-access"));
    }

    [Test]
    public async Task StandaloneClient_WithCustomHttpClient_UpdatesRateLimitsFromResponseHeaders()
    {
        var handler = new StubHandler(_ =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"id":1}""", Encoding.UTF8, "application/json")
            };
            response.Headers.Add("X-RateLimit-Limit", "100,1000");
            response.Headers.Add("X-RateLimit-Usage", "12,340");
            return response;
        });

        using var httpClient = new HttpClient(handler);
        using var strava = new StravaClient(new StravaClientOptions
        {
            AccessToken = "token",
            HttpClient = httpClient
        });

        await strava.Athletes.GetAuthenticatedAsync();

        var info = strava.RateLimits.GetCurrentInfo();
        Assert.That(info, Is.Not.Null);
        Assert.That(info!.FifteenMinuteUsage, Is.EqualTo(12));
        Assert.That(info.DailyUsage, Is.EqualTo(340));
    }

    [Test]
    public async Task StandaloneClient_SnapshotsOptionsOnConstruction()
    {
        string? observedToken = null;
        var handler = new StubHandler(request =>
        {
            observedToken = request.Headers.Authorization?.Parameter;
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"id":1}""", Encoding.UTF8, "application/json")
            };
        });

        using var httpClient = new HttpClient(handler);
        var options = new StravaClientOptions
        {
            AccessToken = "initial-token",
            HttpClient = httpClient
        };

        using var strava = new StravaClient(options);
        options.AccessToken = "mutated-after-construction";

        await strava.Athletes.GetAuthenticatedAsync();

        Assert.That(observedToken, Is.EqualTo("initial-token"));
    }

    [Test]
    public void DerivedClient_CachesLazyServiceInstances()
    {
        using var root = new StravaClient("root-token");
        var derived = root.WithAccessToken("child-token");

        var activitiesFirst = derived.Activities;
        var activitiesSecond = derived.Activities;
        var athletesFirst = derived.Athletes;
        var athletesSecond = derived.Athletes;

        Assert.That(activitiesFirst, Is.SameAs(activitiesSecond));
        Assert.That(athletesFirst, Is.SameAs(athletesSecond));
        Assert.That(activitiesFirst, Is.Not.SameAs(root.Activities));
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responder(request));
    }
}
