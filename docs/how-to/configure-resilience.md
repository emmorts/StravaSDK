---
title: Configure resilience
description: Set retry delays, jitter, and client-side request limits for StravaSDK.
---

# Configure resilience

Every registration includes a resilience handler. Configure its options through the registration overload that accepts `Action<StravaResilienceOptions>`.

```csharp
services.AddStravaClientWithToken(
    (options, serviceProvider) =>
    {
        options.AccessToken = Environment.GetEnvironmentVariable("STRAVA_ACCESS_TOKEN");
        options.RequestsPerFifteenMinutes = 100;
        options.RequestsPerDay = 1000;
    },
    resilience =>
    {
        resilience.MaxRetryAttempts = 4;
        resilience.BaseDelay = TimeSpan.FromMilliseconds(500);
        resilience.MaxDelay = TimeSpan.FromSeconds(15);
        resilience.UseJitter = true;
    });
```

Managed registrations accept the same final resilience callback. Options are resolved once as a singleton snapshot; changing a configuration object later does not rebuild the retry pipeline.

## Defaults

| Option | Default | Behavior |
| --- | --- | --- |
| `MaxRetryAttempts` | 3 | Maximum retries after the initial attempt |
| `BaseDelay` | 1 second | Base for exponential retry delay |
| `MaxDelay` | 30 seconds | Upper bound for backoff and `Retry-After` |
| `UseJitter` | `true` | Applies a 0.5–1.5 multiplier to computed backoff |
| `RequestsPerFifteenMinutes` | 100 | Local fixed-window short-term permit limit |
| `RequestsPerDay` | 1000 | Local fixed-window daily permit limit |

The handler retries `HttpRequestException`, timeouts, and HTTP 429, 502, 503, and 504. It honors a valid `Retry-After` delta or date, capped by `MaxDelay`. Caller cancellation is not treated as a retryable timeout.

Set either request limit to `null` to disable the local limiter pair. Both values must be present for local limiting to be installed.

## Local limits are not Strava's limits

Local limiters belong to one scoped HTTP client. They do not coordinate across scopes, processes, or application instances. Their fixed windows are not synchronized with Strava's natural 15-minute and UTC-daily reset boundaries. They do not queue: when either local window is exhausted, the request fails immediately with `StravaRateLimitExceededException` where `IsClientSideThrottled` is `true`.

Strava applies limits per application and distinguishes overall from non-upload traffic. Read your actual limits from the Strava application dashboard and response headers. Do not assume the SDK defaults match a raised application quota.

## Uploads are not replayed

Requests with `StreamContent`, including multipart content containing a stream, bypass retry. This protects file uploads from resending a consumed body. Open a fresh stream and apply an application-level retry only after reconciling whether the original upload was accepted.

See [Request pipeline](../explanation/request-pipeline.md) for the order of local throttling, retry, and exception mapping, and [Strava's rate-limit documentation](https://developers.strava.com/docs/rate-limits) for server quotas.
