---
title: Authentication and token lifecycle
description: How StravaSDK selects credentials, stores OAuth tokens, refreshes them, and isolates scoped authentication state.
---

# Authentication and token lifecycle

StravaSDK separates OAuth application credentials from athlete access tokens. The client ID and secret identify the application to Strava. Access and refresh tokens authorize work for one athlete.

## Registration modes

| Mode | Initial credential | Store and refresh | OAuth and subscription services |
| --- | --- | --- | --- |
| `AddStravaClientWithToken` | Static access token | Not registered | Not supported |
| `AddStravaClientWithTokenRefresh` | Access token, refresh token, expiration | Seeded on first request; automatic refresh | Supported |
| `AddStravaClient` | Tokens stored after OAuth exchange | Automatic refresh; no token seeded by registration | Supported |
| `AddManagedStravaClient` | Configuration, seeded pair, or externally stored token | Automatic refresh | Supported |

All managed modes default to `MemoryTokenStore`. [Persistent storage](../how-to/store-tokens.md) is a production requirement when refreshed credentials must survive restarts.

## OAuth and refresh sequence

![OAuth authorization and token refresh sequence](../assets/diagrams/oauth-lifecycle.svg)

The SDK refreshes a token when it is expired or within five minutes of expiration. This proactive window reduces the chance that a token expires while a request is in flight. A 401 response is not a refresh signal; credential selection has already happened by then.

Refreshes are coalesced per token key and mode within the process. Validity refresh and forced refresh are separate modes. If the application stores a newer token while a refresh is in flight, a generation check prevents the older refresh result from replacing it.

A terminal invalid-grant response removes the stored token and produces `TokenRefreshException`. The failure is cached for one minute to avoid repeated calls with invalid credentials. Storing a new token through `ITokenManager` clears that failure.

## Request credential precedence

For each data-API request, the HTTP client selects credentials in this order:

1. a one-shot token from `SetAccessTokenForNextRequest`;
2. an explicit token from `SetAccessToken`, `WithAccessToken`, or `WithAuthenticationAsync`;
3. an `Authorization` header already present on the underlying `HttpClient.DefaultRequestHeaders`;
4. a valid token from `ITokenManager`, keyed by the configured OAuth client ID;
5. `TokenStravaClientConfiguration.AccessToken`;
6. no SDK-supplied authorization header.

The one-shot token is consumed immediately before sending. An explicit token remains until replaced and bypasses token-manager lookup. An externally supplied default header also suppresses token-manager lookup because the SDK leaves that header untouched.

Managed configuration access and refresh tokens are seed values for the token store, not a final fallback. A managed configuration without an OAuth client ID cannot use managed-token resolution.

## Scope and shared state

`IStravaClient`, resource services, and `IStravaHttpClient` are scoped. Services in one scope share credential state. Calling `WithAccessToken` on `Activities` therefore also affects `Routes`, `Segments`, and every other data service in that scope.

`ITokenStore` and `TokenRefreshCoordinator` are singletons. `ITokenManager` is scoped, but coordinates through the singleton coordinator. Use a separate service scope for each athlete or request when overriding tokens.

## Revocation

`RevokeTokenAsync` uses the OAuth client ID and secret with HTTP Basic authentication and accepts either an access or refresh token. Revoking one invalidates the associated pair. Remove the local stored token after revocation so future requests fail locally with a clear missing-token error rather than using stale credentials.
