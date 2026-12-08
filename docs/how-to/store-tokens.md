---
title: Persist OAuth tokens
description: Replace StravaSDK's in-memory token store with durable storage and handle concurrent token refreshes.
---

# Persist OAuth tokens

Managed registrations use `MemoryTokenStore` by default. It keeps tokens in a concurrent dictionary in the current process. Restarting or replacing the process loses them, and multiple application instances do not share them.

## Register a custom store

Implement `ITokenStore` using your database or secret store, then register it **before** the managed client:

```csharp
using Microsoft.Extensions.DependencyInjection;
using StravaSDK.TokenManagement;

services.AddStravaTokenManagement<DatabaseTokenStore>();
services.AddManagedStravaClient((options, serviceProvider) =>
{
    options.ClientId = Environment.GetEnvironmentVariable("STRAVA_CLIENT_ID");
    options.ClientSecret = Environment.GetEnvironmentVariable("STRAVA_CLIENT_SECRET");
});
```

`DatabaseTokenStore` is your `ITokenStore` implementation. `AddStravaTokenManagement<TTokenStore>` registers it as a singleton and uses `TryAdd` semantics, so the subsequent managed-client registration preserves it. Registering the custom store directly with `services.AddSingleton<ITokenStore, DatabaseTokenStore>()` before `AddManagedStravaClient` also works.

The store contract has four operations:

```text
StoreTokenAsync(key, token, cancellationToken)
GetTokenAsync(key, cancellationToken) -> OAuthToken or null
RemoveTokenAsync(key, cancellationToken)
HasTokenAsync(key, cancellationToken)
```

Return `null` from `GetTokenAsync` when the key does not exist. `OAuthToken` contains the access token, refresh token, token type, and `ExpiresAt` in Unix seconds.

## Design for token rotation

Strava can invalidate the previous refresh token whenever it issues a new one. A correct store must therefore:

- update the access token, refresh token, and expiration together;
- make each update durable before returning from `StoreTokenAsync`;
- avoid merging fields from old and new token responses;
- tolerate concurrent application instances reading and writing the same key;
- protect stored tokens with encryption and access controls appropriate for credentials.

`TokenManager` coalesces refreshes in one process and prevents an in-flight refresh from overwriting a newer value stored through that manager. A database can add its own concurrency control when several application instances share a store. Do not implement independent refresh logic outside the manager and then overwrite the store with an older response.

Use `ITokenManager.StoreTokenAsync`, `RefreshTokenAsync`, and `RemoveTokenAsync` for application-initiated changes. These methods maintain the manager's coordination state in addition to calling the store.

## Understand the default key

The built-in managed HTTP client calls the token manager with the configured **OAuth client ID** as the key. This is not the athlete ID. The standard managed registration therefore represents one stored token identity per OAuth application configuration.

For an application serving several athletes:

- do not put all athletes' tokens under the same key;
- do not share a mutable scoped client between requests;
- use an explicit athlete token with a separate dependency-injection scope, or compose token management with athlete-specific keys in your application layer.

See [Override access tokens](override-access-tokens.md) for the explicit-token path and its refresh tradeoff.

## Handle terminal refresh failures

When Strava reports an invalid refresh grant, the manager removes the stored token, caches the failure briefly, and throws `TokenRefreshException`. Your application should mark the connection as requiring authorization and start a new OAuth flow. Do not keep retrying the same removed refresh token.

The API reference documents the exact contract under `StravaSDK.TokenManagement.ITokenStore` and `StravaSDK.TokenManagement.ITokenManager`.
