---
title: Handle errors
description: Catch StravaSDK HTTP, rate-limit, token, and cancellation exceptions without losing fault details.
---

# Handle errors

StravaSDK throws typed exceptions for failed HTTP responses, token operations, and unexpected empty responses on single-item endpoints. List endpoints return an empty `IReadOnlyList<T>` when Strava returns `204 No Content` or an empty body.

## Catch specific failures

```csharp
using StravaSDK.Clients.Exceptions;
using StravaSDK.TokenManagement;

try
{
    var athlete = await strava.Athletes.GetAuthenticatedAsync(cancellationToken);
}
catch (StravaRateLimitExceededException exception) when (exception.IsClientSideThrottled)
{
    // A local fixed-window limiter rejected the request before it was sent.
    logger.LogWarning("Local Strava request budget exhausted");
}
catch (StravaRateLimitExceededException exception)
{
    // Strava returned 429. The resilience handler has already exhausted its retries.
    logger.LogWarning("Strava request budget exhausted: {Message}", exception.Message);
}
catch (StravaUnauthorizedException exception)
{
    // The access token is missing, invalid, expired, or revoked.
    logger.LogWarning("Strava authorization failed: {Message}", exception.Message);
}
catch (StravaForbiddenException exception)
{
    // Check the granted scopes and resource visibility.
    logger.LogWarning("Strava access forbidden: {Message}", exception.Message);
}
catch (StravaHttpException exception)
{
    logger.LogError(
        "Strava HTTP {StatusCode}: {Message}; fault: {Fault}",
        (int)exception.StatusCode,
        exception.Message,
        exception.Fault);
}
catch (TokenNotFoundException exception)
{
    // Start OAuth and store the resulting token before making API calls.
    logger.LogWarning("No stored Strava token: {Message}", exception.Message);
}
catch (TokenRefreshException exception)
{
    // Inspect InnerException. Terminal invalid grants require re-authorization.
    logger.LogWarning(exception, "Could not refresh the Strava token");
}
catch (StravaException exception)
{
    // Unexpected empty response or upload processing failure.
    logger.LogError(exception, "Strava SDK error: {Message}", exception.Message);
}
catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
{
    // Preserve normal cancellation behavior.
    throw;
}
```

Catch `TokenNotFoundException` and `TokenRefreshException` before `StravaException` (and do not rely on `StravaHttpException` catching them, since token exceptions derive directly from `StravaException`).

## Retry deliberately

The SDK already retries transient HTTP failures according to its resilience options. Do not wrap every call in another immediate retry loop; nested retries multiply traffic and can worsen throttling.

Add application-level retries only when you have a reason, such as a longer schedule than the SDK's 30-second maximum delay. Use bounded exponential backoff, honor cancellation, and reconcile uncertain writes before retrying. Upload retries need a fresh stream.

A 401 response does not trigger automatic token refresh. Managed refresh happens before a request when the stored token is expired or within five minutes of expiration. Handle 401 by checking token validity, revocation, and granted scopes rather than retrying the same credential.

## Inspect Strava fault data

Every `StravaHttpException` exposes:

- `StatusCode` as `HttpStatusCode`;
- `Fault` when Strava returned a deserializable error body;
- a formatted `Message` derived from the fallback and fault details.

`Fault.Errors` can contain resource, field, and code entries for validation failures. Log those fields without logging access tokens, refresh tokens, authorization headers, or client secrets.

See the [exception reference](../reference/exceptions.md) for every status mapping and [Configure resilience](configure-resilience.md) for retry behavior.
