---
title: Architecture
description: How StravaSDK composes resource services, HTTP infrastructure, token management, and dependency-injection lifetimes.
---

# Architecture

`IStravaClient` is a thin aggregate over ten resource services. It does not contain endpoint logic. Each service translates a typed operation into a relative URL and request body, then delegates transport to the shared `IStravaHttpClient`.

![StravaSDK components and dependency-injection scopes](../assets/diagrams/architecture.svg)

## Resource services

The aggregate exposes Activities, Athletes, Clubs, Gear, OAuth, Routes, Segments, Segment Efforts, Subscriptions, and Uploads. Most data services derive from `StravaService<T>`, which supplies explicit authentication and access to the scoped HTTP client. OAuth and subscription services use the separate authentication API client because they authenticate with application credentials rather than an athlete bearer token.

This split keeps resource contracts independent from transport policy. Adding an endpoint changes its service and models; retry, throttling, credential selection, and error mapping remain centralized.

## Dependency-injection lifetimes

| Service | Lifetime | Consequence |
| --- | --- | --- |
| `IStravaClient` and resource services | Scoped | One aggregate per unit of work |
| `IStravaHttpClient` | Scoped | Authentication and local limiter state are shared within the scope |
| `IStravaConfiguration` | Scoped | Configuration is resolved for the current registration |
| `ITokenManager` | Scoped | Uses the singleton coordinator and store |
| `ITokenStore` | Singleton | Default memory store is process-wide; custom stores should be safe for singleton use |
| `TokenRefreshCoordinator` | Singleton | Coalesces refresh work across scopes in one process |
| `RateLimitState` | Singleton | Shares the latest parsed server rate-limit headers |
| `StravaResilienceOptions` | Singleton | Retry options are captured once when resolved |
| `StravaResilienceHandler` | Transient | Registered in the typed HTTP client pipelines |

Use a scope for each request or unit of work. Do not register the aggregate as a singleton: explicit tokens and one-shot tokens would leak across consumers.

## HTTP infrastructure

`StravaHttpClient` owns request URLs, bearer-token selection, local fixed-window limiters, response streaming, and JSON deserialization. The typed `HttpClient` pipeline contains `StravaResilienceHandler`, which owns retry behavior and records server rate-limit headers.

`AuthenticationApiClient` handles OAuth token and push-subscription calls. It uses the same resilience handler but does not run the data client's athlete-token selection.

## Token management

Managed registrations connect the HTTP client to `ITokenManager` and `ITokenStore`. The store persists complete `OAuthToken` values. The manager implements freshness checks, forced refresh, concurrent refresh coalescing, terminal-failure handling, and protection against stale refresh results overwriting newer tokens.

The default `MemoryTokenStore` is intentionally simple and process-local. Persistent applications replace that single abstraction without changing resource services.

## Design constraints

- The standard managed HTTP client uses the OAuth client ID as its token-store key. It is not a multi-athlete key selector.
- Explicit authentication applies to the whole scope, not one service.
- Streamed request bodies cannot be replayed safely, so uploads bypass retries.
- Absolute URLs are restricted to the configured API host or `www.strava.com` to prevent credential disclosure.
- The library wraps Strava's API; [Strava's reference](https://developers.strava.com/docs/reference/) remains authoritative for endpoint availability, scopes, and service-side behavior.
