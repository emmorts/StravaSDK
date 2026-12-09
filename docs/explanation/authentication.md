---
title: Authentication and token lifecycle
description: How StravaSDK selects credentials, stores OAuth tokens, refreshes them, and isolates derived clients.
---

# Authentication and token lifecycle

StravaSDK separates OAuth application credentials (`ClientId`, `ClientSecret`) from athlete tokens (`AccessToken`, `RefreshToken`, or stored per-key `OAuthToken` records).

## Configuration modes

`StravaClientOptions` covers every authentication mode in one place:

| Scenario | Options configured | Refresh & store behavior |
| --- | --- | --- |
| Quickstart / static token | `AccessToken` only | Sends static bearer token; no automatic refresh |
| Single-athlete auto-refresh | `ClientId`, `ClientSecret`, `AccessToken`, `RefreshToken`, `ExpiresAt` | Seeds `ITokenStore` under `DefaultTokenKey` (or `ClientId`) on first request; refreshes automatically |
| Full OAuth / multi-athlete | `ClientId`, `ClientSecret`, `RedirectUri` (+ `.UseTokenStore<T>()`) | Exchanges codes via `OAuth.ExchangeCodeAsync`, stores per-key tokens, refreshes automatically |

`MemoryTokenStore` is used by default. [Persistent storage](../how-to/store-tokens.md) is required in production when refreshed credentials must survive restarts.

## OAuth and refresh sequence

![OAuth authorization and token refresh sequence](../assets/diagrams/oauth-lifecycle.svg)

The SDK refreshes a token when it is expired or within five minutes of expiration. This proactive window reduces the chance that a token expires while a request is in flight. A 401 response is not a refresh signal; credential selection has already happened by then.

Refreshes are coalesced per token key and mode within the process. Validity refresh and forced refresh are separate modes. If the application stores a newer token while a refresh is in flight, a generation check prevents the older refresh result from replacing it.

A terminal invalid-grant response removes the stored token and produces `TokenRefreshException`. The failure is cached for one minute to avoid repeated calls with invalid credentials. Storing a new token through `ITokenManager` clears that failure.

## Request credential precedence

For each data-API request, `StravaHttpClient` selects credentials in this order:

1. an explicit token bound via `IStravaClient.WithAccessToken(token)`;
2. a managed token resolved from `ITokenManager` for a key bound via `IStravaClient.WithTokenKey(key)`;
3. an `Authorization` header already present on the underlying `HttpClient.DefaultRequestHeaders`;
4. a managed token resolved from `ITokenManager` using `EffectiveDefaultTokenKey` (`DefaultTokenKey ?? ClientId`) when OAuth credentials are configured and either `RefreshToken` is present or `AccessToken` is omitted (seeding the store first if configured);
5. static `StravaClientOptions.AccessToken`;
6. no SDK-supplied authorization header.

An externally supplied `Authorization` header leaves that header untouched and suppresses default token-manager lookup. Explicit `WithAccessToken` clients always bypass `ITokenManager`.

## Multi-athlete isolation

Because `IStravaClient` is immutable with respect to authentication context, `WithAccessToken` and `WithTokenKey` never mutate the root singleton client or sibling clients. Each athlete request can safely derive its own client:

```csharp
var athleteClient = strava.WithTokenKey($"athlete:{athleteId}");
```

## Revocation

`OAuth.RevokeTokenAsync` uses the OAuth client ID and secret with HTTP Basic authentication and accepts either an access or refresh token. Revoking one invalidates the associated pair. Call `Tokens.RemoveTokenAsync(key)` after revocation so future requests fail locally with `TokenNotFoundException` rather than using stale credentials.
