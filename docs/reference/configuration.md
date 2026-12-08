---
title: Configuration reference
description: StravaSDK registration modes, option defaults, service lifetimes, and configuration constraints.
---

# Configuration reference

## Registration modes

| Registration | Automatic refresh | Initial token source | Notes |
| --- | --- | --- | --- |
| `AddStravaClientWithToken` | No | `AccessToken` | Simple jobs and tests; no `ITokenManager` |
| `AddStravaClientWithTokenRefresh` | Yes | Configuration-seeded access/refresh pair | Seeds the store on first request |
| `AddStravaClient` | Yes | Token stored after OAuth exchange | Does not seed a token during registration |
| `AddManagedStravaClient` | Yes | Seeded pair or existing store entry | Exposes the complete managed configuration |

Each registration also has overloads that receive an `IServiceProvider`. The token and OAuth registrations accept a final `Action<StravaResilienceOptions>?` for retry settings.

All modes register the ten resource services, `IStravaClient`, and `IStravaHttpClient` as scoped. `ITokenStore` and `TokenRefreshCoordinator` are singletons in managed modes. `ITokenManager` is scoped. `RateLimitState` and the resolved `StravaResilienceOptions` are singletons.

## Common options

| Option | Default | Notes |
| --- | --- | --- |
| `ApiBaseUrl` | `https://www.strava.com/api/v3/` | Absolute HTTP(S) URL; normalized with a trailing slash |
| `RedirectUri` | `null` | Required when constructing an OAuth authorization URL |
| `RequestsPerFifteenMinutes` | 100 | Local limiter permit count; both rate values are required to enable local limiting |
| `RequestsPerDay` | 1000 | Local limiter permit count |
| `ResilienceOptions.MaxRetryAttempts` | 3 | Retries after the initial request |
| `ResilienceOptions.BaseDelay` | 1 second | Exponential backoff base |
| `ResilienceOptions.MaxDelay` | 30 seconds | Backoff and `Retry-After` cap |
| `ResilienceOptions.UseJitter` | `true` | Random 0.5–1.5 backoff multiplier |

OAuth and managed configurations add `ClientId` and `ClientSecret`. Token-capable configurations add `AccessToken`; refresh-capable configurations also use `RefreshToken` and `ExpiresAt` in Unix seconds. `TokenStravaClientConfiguration` calculates `IsExpired` and `IsNearExpiration`, the latter within five minutes.

!!! important "Option mapping in convenience registrations"
    `AddStravaClient` and `AddStravaClientWithTokenRefresh` map a new managed configuration from their callback objects. They do **not** carry over `ApiBaseUrl` or changes made to `ResilienceOptions` inside those callbacks. Pass the separate resilience callback for retry settings. Use `AddManagedStravaClient` when setting a custom API base URL with managed tokens.

`AddStravaClientWithToken` uses its token configuration directly, so `ApiBaseUrl` and configuration resilience extensions apply there. In all modes, prefer the explicit resilience callback for a consistent configuration style.

## Token store replacement

Managed registrations call `AddStravaTokenManagement()`, which uses `TryAdd` for the coordinator, store, and manager. Register a custom store first:

```csharp
services.AddStravaTokenManagement<DatabaseTokenStore>();
services.AddManagedStravaClient((options, serviceProvider) =>
{
    options.ClientId = clientId;
    options.ClientSecret = clientSecret;
});
```

Without a custom store, `MemoryTokenStore` is used. Tokens are keyed by the configured OAuth client ID in the built-in HTTP client.

## Configuration builder

`StravaClientConfigurationBuilder<T>` supports fluent construction outside dependency injection:

- `WithClientId` and `WithClientSecret` when `T` implements `IOAuth2Configuration`;
- `WithAccessToken` when `T` implements `ITokenConfiguration`;
- `WithRedirectUri`, `WithRateLimiter`, `WithRetryPolicy`, and `DisableRetries`;
- `Build` to return the configured instance.

The builder is not invoked by the dependency-injection registrations. `StravaConfigurationResilienceExtensions` also provides `WithRetryPolicy` and `DisableRetries` directly on `IStravaConfiguration`.

## URL constraints

Relative request paths are appended to `ApiBaseUrl`. Absolute request URLs are accepted only for the configured API host or `www.strava.com`, preventing bearer credentials from being sent to an unexpected host. Invalid base URLs and foreign absolute URLs throw `ArgumentException`.

The generated API reference contains every overload and parameter under `StravaSDK.ServiceCollectionExtensions`, `StravaSDK.TokenManagement.ServiceCollectionExtensions`, and `StravaSDK.Configuration`.
