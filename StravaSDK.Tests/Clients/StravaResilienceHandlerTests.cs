using System.Diagnostics;
using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using StravaSDK.Clients;

namespace StravaSDK.Tests.Clients;

[TestFixture]
public class StravaResilienceHandlerTests
{
    private static HttpMessageInvoker CreateInvoker(StravaResilienceOptions options, HttpMessageHandler inner)
    {
        var handler = new StravaResilienceHandler(NullLogger<StravaResilienceHandler>.Instance, options)
        {
            InnerHandler = inner
        };
        return new HttpMessageInvoker(handler);
    }

    [Test]
    public async Task SendAsync_When503ThenOk_RetriesAndReturnsOk()
    {
        var attempts = 0;
        var stub = new StubHandler((_, _) =>
        {
            attempts++;
            if (attempts == 1)
            {
                return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
            }

            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        using var invoker = CreateInvoker(new StravaResilienceOptions { MaxRetryAttempts = 3, BaseDelay = TimeSpan.Zero }, stub);
        var response = await invoker.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, "https://www.strava.com/api/v3/athlete/activities"),
            CancellationToken.None);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(attempts, Is.EqualTo(2));
    }

    [Test]
    public async Task SendAsync_When400_DoesNotRetry()
    {
        var attempts = 0;
        var stub = new StubHandler((_, _) =>
        {
            attempts++;
            return new HttpResponseMessage(HttpStatusCode.BadRequest);
        });

        using var invoker = CreateInvoker(new StravaResilienceOptions { MaxRetryAttempts = 3, BaseDelay = TimeSpan.Zero }, stub);
        var response = await invoker.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, "https://www.strava.com/api/v3/athlete/activities"),
            CancellationToken.None);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(attempts, Is.EqualTo(1));
    }

    [Test]
    public async Task SendAsync_WhenUnauthorized_DoesNotRetry()
    {
        var attempts = 0;
        var stub = new StubHandler((_, _) =>
        {
            attempts++;
            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
        });

        using var invoker = CreateInvoker(new StravaResilienceOptions { MaxRetryAttempts = 3, BaseDelay = TimeSpan.Zero }, stub);
        var response = await invoker.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, "https://www.strava.com/api/v3/athlete/activities"),
            CancellationToken.None);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        Assert.That(attempts, Is.EqualTo(1));
    }

    [Test]
    public async Task SendAsync_When429WithRetryAfter_RetriesAfterDelay()
    {
        var attempts = 0;
        var stub = new StubHandler((_, _) =>
        {
            attempts++;
            if (attempts == 1)
            {
                var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
                response.Headers.Add("Retry-After", "2");
                return response;
            }

            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        using var invoker = CreateInvoker(
            new StravaResilienceOptions { MaxRetryAttempts = 3, BaseDelay = TimeSpan.FromSeconds(10) },
            stub);

        var stopwatch = Stopwatch.StartNew();
        var response = await invoker.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, "https://www.strava.com/api/v3/athlete/activities"),
            CancellationToken.None);
        stopwatch.Stop();

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(attempts, Is.EqualTo(2));
        Assert.That(stopwatch.Elapsed, Is.GreaterThan(TimeSpan.FromSeconds(1.5)));
    }

    [Test]
    public async Task SendAsync_WhenNetworkException_RetriesAndReturnsOk()
    {
        var attempts = 0;
        var stub = new StubHandler((_, _) =>
        {
            attempts++;
            if (attempts == 1)
            {
                throw new HttpRequestException("Connection failed");
            }

            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        using var invoker = CreateInvoker(new StravaResilienceOptions { MaxRetryAttempts = 3, BaseDelay = TimeSpan.Zero }, stub);
        var response = await invoker.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, "https://www.strava.com/api/v3/athlete/activities"),
            CancellationToken.None);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(attempts, Is.EqualTo(2));
    }

    [Test]
    public void SendAsync_WhenExceedsMaxRetries_ThrowsLastException()
    {
        var attempts = 0;
        var stub = new StubHandler((_, _) =>
        {
            attempts++;
            throw new HttpRequestException("Connection failed");
        });

        using var invoker = CreateInvoker(new StravaResilienceOptions { MaxRetryAttempts = 2, BaseDelay = TimeSpan.Zero }, stub);

        var ex = Assert.ThrowsAsync<HttpRequestException>(async () =>
            await invoker.SendAsync(
                new HttpRequestMessage(HttpMethod.Get, "https://www.strava.com/api/v3/athlete/activities"),
                CancellationToken.None));

        Assert.That(ex, Is.Not.Null);
        Assert.That(attempts, Is.EqualTo(3)); // initial + 2 retries
    }

    [Test]
    public async Task SendAsync_WhenForbidden_DoesNotRetry()
    {
        var attempts = 0;
        var stub = new StubHandler((_, _) =>
        {
            attempts++;
            return new HttpResponseMessage(HttpStatusCode.Forbidden);
        });

        using var invoker = CreateInvoker(new StravaResilienceOptions { MaxRetryAttempts = 3, BaseDelay = TimeSpan.Zero }, stub);
        var response = await invoker.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, "https://www.strava.com/api/v3/athlete/activities"),
            CancellationToken.None);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden));
        Assert.That(attempts, Is.EqualTo(1));
    }

    [Test]
    public async Task SendAsync_ParsesRateLimitHeaders_AndUpdatesState()
    {
        var state = new RateLimitState();
        var stub = new StubHandler((_, _) =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.OK);
            response.Headers.Add("X-RateLimit-Limit", "100,1000");
            response.Headers.Add("X-RateLimit-Usage", "45,850");
            return response;
        });

        var handler = new StravaResilienceHandler(NullLogger<StravaResilienceHandler>.Instance, new StravaResilienceOptions(), state)
        {
            InnerHandler = stub
        };
        using var invoker = new HttpMessageInvoker(handler);

        await invoker.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, "https://www.strava.com/api/v3/athlete/activities"),
            CancellationToken.None);

        var info = state.GetCurrentInfo();
        Assert.That(info, Is.Not.Null);
        Assert.That(info!.FifteenMinuteLimit, Is.EqualTo(100));
        Assert.That(info.FifteenMinuteUsage, Is.EqualTo(45));
        Assert.That(info.DailyLimit, Is.EqualTo(1000));
        Assert.That(info.DailyUsage, Is.EqualTo(850));
    }
    [Test]
    public void SendAsync_WhenCallerCancelsDuringOperation_DoesNotRetry()
    {
        var attempts = 0;
        using var cts = new CancellationTokenSource();

        var stub = new StubHandler((_, ct) =>
        {
            attempts++;
            cts.Cancel();
            ct.ThrowIfCancellationRequested();
            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        using var invoker = CreateInvoker(new StravaResilienceOptions { MaxRetryAttempts = 3, BaseDelay = TimeSpan.Zero }, stub);

        Assert.ThrowsAsync<OperationCanceledException>(async () =>
            await invoker.SendAsync(
                new HttpRequestMessage(HttpMethod.Get, "https://www.strava.com/api/v3/athlete/activities"),
                cts.Token));

        Assert.That(attempts, Is.EqualTo(1));
    }

    [Test]
    public async Task SendAsync_WhenRetrying_DisposesDiscardedResponse()
    {
        var attempts = 0;
        var discardedContent = new TrackingContent();
        var stub = new StubHandler((_, _) =>
        {
            attempts++;
            if (attempts == 1)
            {
                return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                {
                    Content = discardedContent
                };
            }

            return new HttpResponseMessage(HttpStatusCode.OK);
        });

        using var invoker = CreateInvoker(
            new StravaResilienceOptions { MaxRetryAttempts = 1, BaseDelay = TimeSpan.Zero },
            stub);
        var response = await invoker.SendAsync(
            new HttpRequestMessage(HttpMethod.Get, "https://www.strava.com/api/v3/athlete/activities"),
            CancellationToken.None);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(discardedContent.IsDisposed, Is.True);
    }

    [Test]
    public async Task SendAsync_WithStreamedUploadBody_DoesNotRetry()
    {
        var attempts = 0;
        var stub = new StubHandler((_, _) =>
        {
            attempts++;
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        });

        using var invoker = CreateInvoker(
            new StravaResilienceOptions { MaxRetryAttempts = 3, BaseDelay = TimeSpan.Zero },
            stub);
        using var content = new MultipartFormDataContent
        {
            { new StreamContent(new MemoryStream(new byte[] { 1, 2, 3 })), "file", "ride.gpx" }
        };
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://www.strava.com/api/v3/uploads")
        {
            Content = content
        };

        var response = await invoker.SendAsync(request, CancellationToken.None);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.ServiceUnavailable));
        Assert.That(attempts, Is.EqualTo(1));
    }

    private sealed class TrackingContent : HttpContent
    {
        public bool IsDisposed { get; private set; }

        protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context) =>
            Task.CompletedTask;

        protected override bool TryComputeLength(out long length)
        {
            length = 0;
            return true;
        }

        protected override void Dispose(bool disposing)
        {
            IsDisposed = true;
            base.Dispose(disposing);
        }
    }

    private sealed class StubHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, CancellationToken, HttpResponseMessage> _responder;

        public StubHandler(Func<HttpRequestMessage, CancellationToken, HttpResponseMessage> responder)
        {
            _responder = responder;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            return Task.FromResult(_responder(request, cancellationToken));
        }
    }
}
