---
title: Architecture
description: How StravaSDK composes resource services, HTTP infrastructure, token management, and dependency-injection lifetimes.
---

# Architecture

`IStravaClient` is a thread-safe, immutable facade over ten resource services, `Tokens` (`ITokenManager`), and `RateLimits` (`RateLimitState`). Each resource service translates typed operations into relative paths and request payloads, then delegates transport to a shared `IStravaHttpClient`.

![StravaSDK components and dependency-injection lifetimes](../assets/diagrams/architecture.svg)

## Standalone and dependency-injection setup

StravaSDK supports two equivalent entry points backed by the same pipeline:

- **Standalone**: `new StravaClient(accessToken)` or `new StravaClient(StravaClientOptions)` builds its own `SocketsHttpHandler`, `StravaResilienceHandler`, `RateLimitState`, `ITokenStore` (defaulting to `MemoryTokenStore`), and `ITokenManager` without requiring DI or logging packages.
- **Dependency injection**: `services.AddStrava(...)` registers `IStravaClient` and all ten resource services as **singletons** backed by `IHttpClientFactory`'s named `"StravaSDK"` pipeline.

## Dependency-injection lifetimes

| Service | Lifetime | Consequence |
| --- | --- | --- |
| `IStravaClient` and all 10 resource services | Singleton | Safe to inject into controllers, minimal APIs, and `BackgroundService`s |
| `IStravaHttpClient` | Singleton | Resolves an `HttpClient` per request via `IHttpClientFactory`; shares local rate limiters |
| `StravaClientOptions` | Singleton | Validated options snapshot resolved from `IOptions<StravaClientOptions>` |
| `ITokenManager` | Singleton | Coordinates refresh and failure caching across the process |
| `ITokenStore` | Singleton (or adapted Scoped/Transient) | `UseTokenStore<T>(ServiceLifetime.Scoped)` wraps scoped stores with `IServiceScopeFactory` |
| `TokenRefreshCoordinator` | Singleton | Coalesces refresh work per key across concurrent callers |
| `RateLimitState` | Singleton | Shares the latest parsed server rate-limit headers |
| `StravaResilienceOptions` | Singleton | Retry options captured from `StravaClientOptions.Resilience` |
| `StravaResilienceHandler` | Transient | Registered in the named `"StravaSDK"` `HttpClient` pipeline |

## Derived clients without shared-state mutation

`WithAccessToken(token)` and `WithTokenKey(key)` return lightweight derived `IStravaClient` instances bound to an immutable `StravaAuthContext`. Derived clients share the parent's `HttpClient` provider, local fixed-window rate limiters, `RateLimits`, and `Tokens` without mutating the parent client or any sibling client.

## HTTP infrastructure

`StravaHttpClient` owns request URL resolution, bearer-token selection, local fixed-window limiters, raw string/stream reading, and resilient JSON deserialization. Its `HttpClient` pipeline runs `StravaResilienceHandler`, which owns retry behavior and updates `RateLimitState`.

`AuthenticationApiClient` handles OAuth token and push-subscription calls. It uses the same resilience handler without the data client's athlete bearer-token resolution.

## Token management

Managed token lookup connects `StravaHttpClient` to `ITokenManager` and `ITokenStore`. The store persists complete `OAuthToken` values (with `ExpiresAt` as a UTC `DateTimeOffset`). The manager implements freshness checks, forced refresh, concurrent refresh coalescing, terminal-failure handling, and protection against stale refresh results overwriting newer tokens.

The default `MemoryTokenStore` is intentionally simple and process-local. Production applications call `.UseTokenStore<T>()` (or set `options.TokenStore`) without changing any resource service calls.
