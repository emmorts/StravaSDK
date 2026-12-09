---
title: Persist OAuth tokens
description: Replace StravaSDK's in-memory token store with durable singleton or scoped storage and handle concurrent token refreshes.
---

# Persist OAuth tokens

`AddStrava` and `StravaClient` use `MemoryTokenStore` by default. It keeps tokens in a concurrent dictionary in the current process. Restarting or replacing the process loses them, and multiple application instances do not share them.

## Register a custom store

Implement `ITokenStore` using your database or secret store, then chain `.UseTokenStore<TTokenStore>()` on `AddStrava`:

```csharp
using Microsoft.Extensions.DependencyInjection;
using StravaSDK;

services
    .AddStrava(configuration.GetSection("Strava"))
    .UseTokenStore<DatabaseTokenStore>(ServiceLifetime.Scoped);
```

`UseTokenStore<T>` defaults to `ServiceLifetime.Singleton`. When `ServiceLifetime.Scoped` or `ServiceLifetime.Transient` is passed (for example, when `DatabaseTokenStore` injects an Entity Framework Core `DbContext`), the SDK automatically wraps it so singleton token management creates a fresh DI scope for each store operation.

For standalone `StravaClient` instances outside DI, assign `options.TokenStore = new MyTokenStore();`.

The store contract has four operations:

```text
StoreTokenAsync(key, token, cancellationToken)
GetTokenAsync(key, cancellationToken) -> OAuthToken or null
RemoveTokenAsync(key, cancellationToken)
HasTokenAsync(key, cancellationToken)
```

Return `null` from `GetTokenAsync` when the key does not exist. `OAuthToken` contains `AccessToken`, `RefreshToken`, `TokenType`, and `ExpiresAt` as a UTC `DateTimeOffset`.

## Design for token rotation

Strava can invalidate the previous refresh token whenever it issues a new one. A correct store must therefore:

- update the access token, refresh token, and expiration together;
- make each update durable before returning from `StoreTokenAsync`;
- avoid merging fields from old and new token responses;
- tolerate concurrent application instances reading and writing the same key;
- protect stored tokens with encryption and access controls appropriate for credentials.

`TokenManager` coalesces refreshes in one process and prevents an in-flight refresh from overwriting a newer value stored through that manager. A database can add its own concurrency control when several application instances share a store. Do not implement independent refresh logic outside the manager and then overwrite the store with an older response.

Use `ITokenManager` (`strava.Tokens.StoreTokenAsync`, `RefreshTokenAsync`, and `RemoveTokenAsync`) for application-initiated changes. These methods maintain the manager's coordination state in addition to calling the store.

## Multi-athlete token keys

When no explicit key is bound, the client uses `StravaClientOptions.DefaultTokenKey` or `StravaClientOptions.ClientId` as the token-store key.

For an application serving multiple athletes, give each athlete their own key (for example `$"athlete:{athleteId}"`) and derive an immutable client per athlete with `strava.WithTokenKey(...)`:

```csharp
var athleteClient = strava.WithTokenKey($"athlete:{athleteId}");
var activities = await athleteClient.Activities.ListAsync(cancellationToken: ct);
```

See [Multi-athlete and explicit tokens](override-access-tokens.md) for both `WithTokenKey` and `WithAccessToken`.

## Handle terminal refresh failures

When Strava reports an invalid refresh grant, the manager removes the stored token, caches the failure briefly, and throws `TokenRefreshException`. Your application should mark the connection as requiring authorization and start a new OAuth flow. Do not keep retrying the same removed refresh token.

The API reference documents the exact contract under `StravaSDK.TokenManagement.ITokenStore` and `StravaSDK.TokenManagement.ITokenManager`.
