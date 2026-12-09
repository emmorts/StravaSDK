---
title: Multi-athlete and explicit tokens
description: Bind requests to a specific token-store key or explicit access token using lightweight, thread-safe derived clients.
---

# Multi-athlete and explicit tokens

When an application serves multiple athletes or obtains access tokens from an external source, create a lightweight derived `IStravaClient` with `WithTokenKey` or `WithAccessToken`. Derived clients share the parent client's HTTP pipeline, rate limiters, and `RateLimits` state without mutating the parent client.

## Bind to a multi-athlete token key (automatic refresh)

When tokens are stored in `ITokenStore` under per-user or per-athlete keys, call `WithTokenKey` to get a client that automatically retrieves and refreshes that user's token:

```csharp
var userClient = strava.WithTokenKey($"athlete:{userId}");

// Reads and refreshes the token stored under "athlete:{userId}"
var athlete = await userClient.Athletes.GetAuthenticatedAsync(cancellationToken);
```

Calling `userClient.OAuth.ExchangeCodeAsync(code)` also defaults to storing the exchanged token under `"athlete:{userId}"`.

Because `WithTokenKey` creates a new immutable wrapper and never mutates the singleton `strava` instance, it is safe to call concurrently across incoming HTTP requests or background workers.

## Use an explicit access token (external refresh)

When access tokens are supplied directly from an external source (such as an authentication cookie or external vault):

```csharp
var userClient = strava.WithAccessToken(athleteAccessToken);

var activities = await userClient.Activities.ListAsync(
    page: 1,
    perPage: 30,
    cancellationToken: cancellationToken);
```

!!! warning "Explicit tokens bypass `ITokenManager`"
    `WithAccessToken` takes precedence over `ITokenManager`. Requests use the supplied token directly and do not automatically refresh it. Refresh or replace the token in your application when using this path.

## Disposing derived clients

Disposing a derived client returned by `WithAccessToken` or `WithTokenKey` is a safe no-op and does **not** dispose the parent client's rate limiters or `HttpClient`.

The complete precedence order is in [Authentication](../explanation/authentication.md#request-credential-precedence).
