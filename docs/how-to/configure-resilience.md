---
title: Configure resilience
description: Set retry delays, jitter, and client-side request limits on StravaClientOptions.
---

# Configure resilience

Every `StravaClient` and `AddStrava` registration includes a resilience handler and optional local rate limiting. Configure both through `StravaClientOptions.Resilience` and `StravaClientOptions.RateLimit`:

```csharp
using StravaSDK;

services.AddStrava(options =>
{
    options.AccessToken = Environment.GetEnvironmentVariable("STRAVA_ACCESS_TOKEN");

    options.RateLimit.Enabled = true;
    options.RateLimit.RequestsPerFifteenMinutes = 100;
    options.RateLimit.RequestsPerDay = 1000;

    options.Resilience.MaxRetryAttempts = 4;
    options.Resilience.BaseDelay = TimeSpan.FromMilliseconds(500);
    options.Resilience.MaxDelay = TimeSpan.FromSeconds(15);
    options.Resilience.UseJitter = true;
});
```

The same `StravaClientOptions` properties apply when instantiating `new StravaClient(options)` directly or binding from `IConfiguration`. Options are captured when the client is constructed; changing them later does not rebuild the retry pipeline.

## Defaults

| Option | Default | Behavior |
| --- | --- | --- |
| `Resilience.MaxRetryAttempts` | 3 | Maximum retries after the initial attempt (set to `0` to disable retries) |
| `Resilience.BaseDelay` | 1 second | Base for exponential retry delay |
| `Resilience.MaxDelay` | 30 seconds | Upper bound for backoff and `Retry-After` |
| `Resilience.UseJitter` | `true` | Applies a 0.5–1.5 multiplier to computed backoff |
| `RateLimit.Enabled` | `true` | Enables local fixed-window rate limiting |
| `RateLimit.RequestsPerFifteenMinutes` | 100 | Local fixed-window short-term permit limit |
| `RateLimit.RequestsPerDay` | 1000 | Local fixed-window daily permit limit |

The handler retries `HttpRequestException`, timeouts, and HTTP 429, 502, 503, and 504. It honors a valid `Retry-After` delta or date, capped by `MaxDelay`. Caller cancellation is not treated as a retryable timeout.

Set `options.RateLimit.Enabled = false` to disable local rate limiting and rely solely on Strava's HTTP 429 responses and retry backoff.

## Local limits are not Strava's limits

Local limiters are shared across a `StravaClient` and all derived clients created via `WithAccessToken` or `WithTokenKey`. They do not coordinate across separate processes or application instances, and their fixed windows are not synchronized with Strava's natural 15-minute and UTC-daily reset boundaries. They do not queue: when either local window is exhausted, the request fails immediately with `StravaRateLimitExceededException` where `IsClientSideThrottled` is `true`.

Strava applies limits per application and distinguishes overall from non-upload traffic. Inspect `strava.RateLimits.GetCurrentInfo()` and `strava.RateLimits.IsNearLimit()` to observe the latest `X-RateLimit-Limit` and `X-RateLimit-Usage` headers returned by Strava. Do not assume the SDK defaults match a raised application quota.

## Uploads are not replayed

Requests with `StreamContent`, including multipart content containing a stream, bypass retry. This protects file uploads from resending a consumed body. Open a fresh stream and apply an application-level retry only after reconciling whether the original upload was accepted.

See [Request pipeline](../explanation/request-pipeline.md) for the order of local throttling, retry, and exception mapping, and [Strava's rate-limit documentation](https://developers.strava.com/docs/rate-limits) for server quotas.
