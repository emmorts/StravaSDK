using System.Net;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;
using StravaSDK.Telemetry;

namespace StravaSDK.Clients;

/// <summary>
/// A delegating handler that provides resilience for Strava API requests using Polly.
/// Retries transient HTTP failures, honors server-side <strong>Retry-After</strong> headers,
/// and parses Strava rate-limit headers for observability.
/// </summary>
public sealed class StravaResilienceHandler : DelegatingHandler
{
    private readonly ILogger<StravaResilienceHandler> _logger;
    private readonly RateLimitState? _rateLimitState;
    private readonly ResiliencePipeline<HttpResponseMessage> _pipeline;

    /// <summary>
    /// Initializes a new instance of the <see cref="StravaResilienceHandler"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    /// <param name="options">The resilience options.</param>
    /// <param name="rateLimitState">The optional rate-limit state tracker.</param>
    public StravaResilienceHandler(
        ILogger<StravaResilienceHandler> logger,
        StravaResilienceOptions options,
        RateLimitState? rateLimitState = null)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _rateLimitState = rateLimitState;
        _pipeline = BuildPipeline(options ?? throw new ArgumentNullException(nameof(options)));
    }

    /// <inheritdoc />
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        // Streamed bodies (uploads) cannot be replayed, so retrying them would resend
        // an already-consumed stream.
        var response = HasNonReplayableContent(request.Content)
            ? await base.SendAsync(request, cancellationToken)
            : await _pipeline.ExecuteAsync(
                async token => await base.SendAsync(request, token),
                cancellationToken);

        _rateLimitState?.UpdateFromHeaders(response.Headers);

        return response;
    }

    private static bool HasNonReplayableContent(HttpContent? content) =>
        content switch
        {
            null => false,
            StreamContent => true,
            MultipartContent multipart => multipart.Any(HasNonReplayableContent),
            _ => false
        };

    private ResiliencePipeline<HttpResponseMessage> BuildPipeline(StravaResilienceOptions options)
    {
        return new ResiliencePipelineBuilder<HttpResponseMessage>()
            .AddRetry(new RetryStrategyOptions<HttpResponseMessage>
            {
                MaxRetryAttempts = options.MaxRetryAttempts,
                Delay = options.BaseDelay,
                MaxDelay = options.MaxDelay,
                BackoffType = DelayBackoffType.Exponential,
                ShouldHandle = new PredicateBuilder<HttpResponseMessage>()
                    .Handle<HttpRequestException>()
                    .Handle<TaskCanceledException>(IsTimeoutException)
                    .HandleResult(IsRetryableStatusCode),
                DelayGenerator = args => ValueTask.FromResult<TimeSpan?>(GetRetryDelay(args, options)),
                OnRetry = args =>
                {
                    // The discarded response would otherwise hold its connection open.
                    args.Outcome.Result?.Dispose();

                    StravaTelemetry.HttpRetries.Add(1);
                    if (_logger.IsEnabled(LogLevel.Warning))
                    {
                        StravaLog.RetryingRequest(
                            _logger,
                            args.AttemptNumber + 1,
                            options.MaxRetryAttempts,
                            GetRetryReason(args.Outcome));
                    }
                    return ValueTask.CompletedTask;
                }
            })
            .Build();
    }

    private static bool IsTimeoutException(TaskCanceledException exception)
    {
        return exception.InnerException is TimeoutException ||
               !exception.CancellationToken.IsCancellationRequested;
    }

    private static bool IsRetryableStatusCode(HttpResponseMessage response)
    {
        return response.StatusCode == HttpStatusCode.TooManyRequests ||
               response.StatusCode == HttpStatusCode.ServiceUnavailable ||
               response.StatusCode == HttpStatusCode.BadGateway ||
               response.StatusCode == HttpStatusCode.GatewayTimeout;
    }

    private static TimeSpan? GetRetryDelay(RetryDelayGeneratorArguments<HttpResponseMessage> args, StravaResilienceOptions options)
    {
        if (args.Outcome.Result?.Headers.RetryAfter is { } retryAfter)
        {
            if (retryAfter.Delta is { } delta)
            {
                return Clamp(delta, options);
            }

            if (retryAfter.Date is { } date)
            {
                var remaining = date - DateTimeOffset.UtcNow;
                return Clamp(remaining > TimeSpan.Zero ? remaining : TimeSpan.Zero, options);
            }
        }

        return CalculateBackoff(args.AttemptNumber, options);
    }

    private static TimeSpan Clamp(TimeSpan delay, StravaResilienceOptions options) =>
        delay > options.MaxDelay ? options.MaxDelay : delay;

    private static TimeSpan CalculateBackoff(int attemptNumber, StravaResilienceOptions options)
    {
        var delay = options.BaseDelay * Math.Pow(2, attemptNumber);
        if (options.UseJitter)
        {
            var jitter = Random.Shared.NextDouble() + 0.5; // 0.5x to 1.5x
            delay *= jitter;
        }

        if (delay > options.MaxDelay)
        {
            delay = options.MaxDelay;
        }

        return delay;
    }

    private static string GetRetryReason(Outcome<HttpResponseMessage> outcome)
    {
        if (outcome.Exception is not null)
        {
            return $"exception: {outcome.Exception.GetType().Name}";
        }

        if (outcome.Result is not null)
        {
            return $"HTTP {(int)outcome.Result.StatusCode}";
        }

        return "unknown";
    }
}
