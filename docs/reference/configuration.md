---
title: Configuration reference
description: StravaSDK standalone constructors, AddStrava DI registration, option defaults, and service lifetimes.
---

# Configuration reference

## Entry points

### Standalone

```csharp title="Program.cs"
using StravaSDK;

using var strava = new StravaClient(accessToken);
// or with OAuth and automatic token refresh:
using var strava = new StravaClient(new StravaClientOptions
{
    ClientId = "...",
    ClientSecret = "...",
    AccessToken = "...",
    RefreshToken = "...",
    ExpiresAt = DateTimeOffset.UtcNow.AddHours(6)
});
```

### Dependency injection

All DI scenarios use `services.AddStrava(...)` returning `IStravaBuilder`:

=== "Program.cs"

    ```csharp
    builder.Services
        .AddStrava(builder.Configuration.GetSection("Strava"))
        .UseTokenStore<DatabaseTokenStore>(ServiceLifetime.Scoped);
    ```

=== "appsettings.json"

    ```json
    {
      "Strava": {
        "ClientId": "12345",
        "ClientSecret": "...",
        "RedirectUri": "https://app.example.com/auth/strava/callback",
        "RateLimit": {
          "Enabled": true,
          "RequestsPerFifteenMinutes": 100,
          "RequestsPerDay": 1000
        },
        "Resilience": {
          "MaxRetryAttempts": 3
        }
      }
    }
    ```

| Overload | Purpose |
| --- | --- |
| `AddStrava()` | Registers services with default `StravaClientOptions` |
| `AddStrava(Action<StravaClientOptions>)` | Configures options inline |
| `AddStrava(Action<StravaClientOptions, IServiceProvider>)` | Configures options using resolved DI services |
| `AddStrava(IConfiguration)` | Binds `StravaClientOptions` from a configuration section |

`IStravaBuilder` adds:

- `.UseTokenStore<TTokenStore>(ServiceLifetime lifetime = ServiceLifetime.Singleton)` to replace `MemoryTokenStore` (automatically adapting `Scoped` or `Transient` stores via `IServiceScopeFactory`).
- `.ConfigureHttpClient(Action<HttpClient>)` and `.ConfigureHttpClient(Action<IServiceProvider, HttpClient>)` to customize the named `"StravaSDK"` `HttpClient`.

## Lifetimes

`IStravaClient`, all ten resource services, `IStravaHttpClient`, `IAuthenticationApiClient`, `ITokenManager`, `TokenRefreshCoordinator`, `RateLimitState`, `StravaClientOptions`, and `StravaResilienceOptions` are registered as singletons. `StravaResilienceHandler` is transient. Logging falls back to `NullLoggerFactory` when `AddLogging()` is not registered.

## `StravaClientOptions`

| Option | Default | Notes |
| --- | --- | --- |
| `AccessToken` | `null` | Static bearer token or initial seed access token |
| `RefreshToken` | `null` | Refresh token used to seed automatic refresh |
| `ExpiresAt` | `null` | UTC `DateTimeOffset` expiration of the initial token (`UnixEpoch` if omitted during seeding) |
| `ClientId` | `null` | OAuth2 client ID (required for OAuth, automatic refresh, and webhooks) |
| `ClientSecret` | `null` | OAuth2 client secret |
| `RedirectUri` | `null` | Required by `OAuth.GetAuthorizationUri` |
| `DefaultTokenKey` | `null` | Default `ITokenManager` key; falls back to `ClientId` when omitted |
| `ApiBaseUrl` | `https://www.strava.com/api/v3/` | Absolute HTTP(S) URL; normalized with a trailing slash |
| `RateLimit.Enabled` | `true` | Enables local fixed-window rate limiting |
| `RateLimit.RequestsPerFifteenMinutes` | `100` | Local short-term permit count (must be > 0 when enabled) |
| `RateLimit.RequestsPerDay` | `1000` | Local daily permit count (must be > 0 when enabled) |
| `Resilience.MaxRetryAttempts` | `3` | Retries after the initial request (`0` disables retries) |
| `Resilience.BaseDelay` | `1s` | Exponential backoff base |
| `Resilience.MaxDelay` | `30s` | Backoff and `Retry-After` cap |
| `Resilience.UseJitter` | `true` | Random 0.5–1.5 backoff multiplier |
| `HttpClient` | `null` | Optional `HttpClient` for standalone `StravaClient` only |
| `LoggerFactory` | `null` | Optional `ILoggerFactory` for standalone `StravaClient` only |
| `TokenStore` | `null` | Optional `ITokenStore` for standalone `StravaClient` only |

## URL constraints

Relative request paths are appended to `ApiBaseUrl`. Absolute request URLs are accepted only for the configured API host or `www.strava.com`, preventing bearer credentials from being sent to an unexpected host. Invalid base URLs and foreign absolute URLs throw `ArgumentException`.

The generated API reference contains every overload and parameter under `StravaSDK` and `StravaSDK.TokenManagement`.
