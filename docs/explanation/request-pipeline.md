---
title: Request pipeline
description: The order of authentication, local throttling, retries, HTTP error mapping, and response deserialization.
---

# Request pipeline

A resource service call passes through several policies in a fixed order. Understanding that order explains which exceptions surface and which operations consume server quota.

![StravaSDK request sequence](../assets/diagrams/request-pipeline.svg)

## 1. Resolve authentication

`StravaHttpClient` selects an explicit token, key-bound managed token, external header, default managed token, or static token according to the [authentication precedence](authentication.md#request-credential-precedence). Managed lookup can seed the store and refresh a token before local throttling.

## 2. Acquire local permits

When `StravaRateLimitOptions.Enabled` is `true`, the shared transport acquires one short-term and one daily permit. Neither limiter queues. Failure throws `StravaRateLimitExceededException` with `IsClientSideThrottled=true` before the underlying `HttpClient` sends a request.

The permits cover one logical SDK call and are shared across a client and all derived clients (`WithAccessToken` / `WithTokenKey`). HTTP retries inside the resilience handler do not acquire additional local permits, although Strava counts each actual request against server quotas.

## 3. Execute the resilience pipeline

The handler retries request exceptions, timeouts, and HTTP 429, 502, 503, and 504. The default is three retries with exponential backoff, jitter, and a 30-second maximum delay. `Retry-After` overrides computed backoff but is capped by the same maximum.

Retryable response objects are disposed before another attempt. Caller cancellation stops the operation. Streamed and multipart-stream bodies bypass this pipeline because they cannot be replayed safely.

## 4. Map HTTP failures

After the final response arrives, the response handler:

1. leaves success responses untouched;
2. attempts to read a Strava `Fault` from an error body;
3. maps the status to a typed `StravaHttpException`;
4. records telemetry and logs the error;
5. throws the mapped exception.

A final 429 becomes `StravaRateLimitExceededException` with `IsClientSideThrottled=false`. A 401 does not loop back to token resolution or refresh.

## 5. Read the successful body

- JSON GET and typed write operations deserialize into the requested model; single-item services throw `StravaException` if Strava returns an unexpected empty body, while list services return an empty `IReadOnlyList<T>`.
- `GetStringAsync` (used by `Routes.ExportGpxAsync` and `ExportTcxAsync`) returns the raw body string without JSON deserialization.
- `GetStreamAsync` returns a response-owning stream; `204 No Content` becomes `Stream.Null`.
- Methods returning `HttpResponseMessage` leave response disposal to their caller.

The [serialization explanation](serialization.md) describes tolerant enum handling and malformed-property recovery.

## Observability

Subscribe to the `StravaSDK` `ActivitySource` and `StravaSDK` meter through OpenTelemetry or .NET diagnostics. HTTP client spans use the name `strava.http`. Available counters are:

| Instrument | Counts |
| --- | --- |
| `strava.http.requests` | Responses received |
| `strava.http.retries` | Retry attempts |
| `strava.http.errors` | Unsuccessful HTTP responses |
| `strava.rate_limit.exceeded` | Local and server rate-limit events |
| `strava.token.refresh` | Token refresh attempts |

Request logging sanitizes query values in debug URLs. Applications must still avoid logging bearer tokens, refresh tokens, client secrets, and authorization headers in their own code.
