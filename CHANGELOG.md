# Changelog

All notable changes to this project will be documented in this file.

## [1.0.0] - 2026-12-09

### Added
- **Standalone client constructors**: `new StravaClient(accessToken)` and `new StravaClient(StravaClientOptions)` work without dependency injection or logging packages, with retries, rate limiting, and token refresh included out of the box.
- **Unified configuration & DI builder**: `StravaClientOptions`, `StravaRateLimitOptions`, and `services.AddStrava(...)` returning `IStravaBuilder` (with `IConfiguration` binding, `.UseTokenStore<T>(ServiceLifetime)` including `Scoped` and `Transient` EF Core stores, and `.ConfigureHttpClient(...)`).
- **Immutable derived clients**: `IStravaClient.WithAccessToken(string)` and `IStravaClient.WithTokenKey(string)` return lightweight, thread-safe derived clients sharing the HTTP pipeline and rate limiters, enabling first-class multi-athlete automatic token refresh.
- **Client observability & token access**: `IStravaClient.Tokens` (`ITokenManager`) and `IStravaClient.RateLimits` (`RateLimitState`).
- **Upload polling helpers**: `IUploadService.WaitForCompletionAsync` and `IUploadService.CreateAndWaitAsync`.
- **Athlete weight helper**: `IAthleteService.UpdateWeightAsync(decimal weightKg)`.
- **Raw string transport**: `IStravaHttpClient.GetStringAsync` for non-JSON responses.
- **UTC expiration convenience**: `ExpiresAtUtc` on `GetTokenResponse` and `RefreshTokenResponse`.

### Fixed
- **GPX and TCX route string exports**: `IRouteService.ExportGpxAsync` and `ExportTcxAsync` now read raw XML via `GetStringAsync` instead of attempting JSON deserialization.
- **Shared rate limiting**: Client-side rate limiters are shared across `WithAccessToken` / `WithTokenKey` derived clients and DI registrations rather than duplicated per scope.
- **No `AddLogging()` requirement**: DI registrations fall back to `NullLoggerFactory` when logging is not configured.
- **Safe `IHttpClientFactory` lifetime**: Singleton `IStravaClient` obtains `HttpClient` instances through `IHttpClientFactory` per request rather than pinning a single instance.
- **OAuth & telemetry security hardening**: OAuth token exchange and refresh send credentials in `application/x-www-form-urlencoded` POST bodies rather than URL query strings, URL parameters are escaped consistently, and OpenTelemetry `url.path` tags omit query strings.
- **Refresh coalescing & options snapshotting**: `TokenRefreshCoordinator` atomically coalesces concurrent refreshes per token key with cancellation support, and `StravaClient` snapshots options on construction while keeping `RateLimitState` updated even with custom `HttpClient`s.
- **Options & parameter validation**: Added `IValidateOptions<StravaClientOptions>` validation and consistent ID/pagination validation across all services.

### Performance
- **Fast-path JSON deserialization**: UTF-8 span deserialization in `ResilientJsonDeserializer` before DOM fallback.
- **Lower-allocation transport & logging**: `HttpCompletionOption.ResponseHeadersRead` streaming in `GetStreamAsync`, lazy C# 14 `field`-backed service properties on `StravaClient`, lock-free `RateLimitState`, and source-generated `[LoggerMessage]` logging.

### Breaking Changes

| Area | Before | After |
| --- | --- | --- |
| DI registration | `AddStravaClient`, `AddStravaClientWithToken`, `AddStravaClientWithTokenRefresh`, `AddManagedStravaClient` | Unified `services.AddStrava(...)` returning `IStravaBuilder` |
| Token store registration | Order-dependent `AddStravaTokenManagement<T>()` before `AddManagedStravaClient` (Singleton only) | `services.AddStrava(...).UseTokenStore<T>(ServiceLifetime.Scoped \| Singleton)` |
| Configuration types | `StravaClientConfiguration`, `TokenStravaClientConfiguration`, `OAuth2StravaClientConfiguration`, `ManagedStravaClientConfiguration`, `StravaClientConfigurationBuilder<T>`, `StravaConfigurationResilienceExtensions` | Single `StravaClientOptions` (with `RateLimit` and `Resilience` nested options) |
| Service lifetime | `IStravaClient` and resource services registered as `Scoped` | `IStravaClient` and resource services registered as thread-safe `Singleton` |
| Auth overrides | `IStravaService<T>`, `WithAccessToken` mutating shared scope, `WithAuthenticationAsync`, `IAuthentication`, `BearerAuthentication`, `SetAccessTokenForNextRequest` | `strava.WithAccessToken(token)` and `strava.WithTokenKey(key)` returning immutable derived `IStravaClient`s |
| Token expiration | `OAuthToken.ExpiresAt`, `TokenStravaClientConfiguration.ExpiresAt`, `ManagedStravaClientConfiguration.ExpiresAt` as `long` Unix seconds | `DateTimeOffset` on `OAuthToken.ExpiresAt` and `StravaClientOptions.ExpiresAt` |
| Activity date filters | `long? before`, `long? after` (Unix seconds) | `DateTimeOffset? before`, `DateTimeOffset? after` |
| Service method names | Redundant resource nouns (`GetActivityAsync`, `ListActivitiesAsync`, `GetAllActivitiesAsync`, `GetAuthenticatedAthleteAsync`, `GetRouteByIdAsync`, `GetRoutesByAthleteIdAsync`, `ExportRouteAsGpxAsync`, `GetRequestAccessUri`, `GetTokenAsync`, etc.) | Concise resource-scoped names (`Activities.GetAsync`, `Activities.ListAsync`, `Activities.ListAllAsync`, `Athletes.GetAuthenticatedAsync`, `Routes.GetAsync`, `Routes.ListForAthleteAsync`, `Routes.ExportGpxAsync`, `OAuth.GetAuthorizationUri`, `OAuth.ExchangeCodeAsync`, etc.) |
| Return types & nullability | Nullable `T?` on single-item calls; mixed `IList<T>?`, `T[]`, `IEnumerable<T>` on list calls | Non-null `T` on single-item calls (throws `StravaException` on unexpected empty body); `IReadOnlyList<T>` on list calls (empty list on 204/empty) |
| Optional parameters | `GetActivityAsync(id, bool? includeAllEfforts)`, `OAuth`/`Subscription` methods requiring `CancellationToken` | `includeAllEfforts = null` and `CancellationToken cancellationToken = default` everywhere |
| `StravaResilienceOptions` namespace | `StravaSDK.Clients.StravaResilienceOptions` | `StravaSDK.StravaResilienceOptions` |
| `IStravaHttpClient` | Exposed `SetAccessToken`, `SetAccessTokenForNextRequest`, `AddRateLimiter`, `RefreshTokenAsync`, and raw `PostAsync` returning `HttpResponseMessage` | Removed mutable and raw-response methods; added `GetStringAsync` |
| `ISegmentService.ExploreAsync` | Accepted raw comma-separated `string bounds` | Accepts typed `Coordinates southWest, Coordinates northEast` or `ExploreSegmentsRequest` |
| `ValidationHelper` | Public class in `StravaSDK.Common` | Made `internal` |
| `StravaException` | `abstract` with `protected` constructors | Concrete class with `public` constructors |
