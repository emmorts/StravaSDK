---
title: Override access tokens
description: Use an explicit token for a dependency-injection scope or a one-shot token for one Strava request.
---

# Override access tokens

Explicit tokens are useful when authentication is managed outside the SDK or when each request belongs to a different athlete. They change authentication on the scoped `IStravaHttpClient`, not on an individual resource model.

## Use a token for the current scope

```csharp
using var scope = serviceProvider.CreateScope();
var strava = scope.ServiceProvider.GetRequiredService<IStravaClient>();

strava.Activities.WithAccessToken(athleteAccessToken);

var activities = await strava.Activities.ListActivitiesAsync(
    page: 1,
    perPage: 30,
    cancellationToken: cancellationToken);
```

`WithAccessToken` changes the shared scoped HTTP client. Every resource service resolved from the same scope now uses that token until it is replaced. `WithAuthenticationAsync` accepts an `IAuthentication` provider and has the same effect after asynchronously obtaining its token.

!!! warning "Explicit tokens bypass managed-token lookup"
    An explicit token takes precedence over `ITokenManager`. Requests continue using it even when it expires; they do not automatically replace it from the token store. Refresh or replace the token in your application when using this path.

Create one scope per athlete request or unit of work. Do not mutate the token on a scope shared by concurrent operations; the last token set can affect another operation.

## Use a token for one request

Resolve the low-level client in the same scope and set a one-shot token:

```csharp
var httpClient = scope.ServiceProvider.GetRequiredService<IStravaHttpClient>();
httpClient.SetAccessTokenForNextRequest(athleteAccessToken);

var athlete = await strava.Athletes.GetAuthenticatedAthleteAsync(cancellationToken);
```

The next request consumes the token and subsequent requests return to the normal precedence rules. The token remains pending if local throttling rejects the operation before an HTTP request is created, so do not set a different one-shot token concurrently on the same scope.

For repeated work with one athlete, `WithAccessToken` is clearer than setting a one-shot token before every call. For applications that need automatic refresh for multiple athlete identities, see the storage-key limitation in [Persist OAuth tokens](store-tokens.md#understand-the-default-key).

The complete precedence order is in [Authentication](../explanation/authentication.md#request-credential-precedence).
