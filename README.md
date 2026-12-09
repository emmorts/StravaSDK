<p align="center">
  <img src="https://raw.githubusercontent.com/emmorts/StravaSDK/main/docs/assets/brand/logo.svg" width="88" alt="StravaSDK route mark">
</p>
<p align="center">
  <a href="https://github.com/emmorts/StravaSDK/actions/workflows/docs.yml"><img src="https://github.com/emmorts/StravaSDK/actions/workflows/docs.yml/badge.svg" alt="Documentation build status"></a>
  <a href="https://github.com/emmorts/StravaSDK/actions/workflows/security.yml"><img src="https://github.com/emmorts/StravaSDK/actions/workflows/security.yml/badge.svg" alt="Secret scanning status"></a>
</p>

# StravaSDK

An asynchronous .NET 10 client for the [Strava v3 API](https://developers.strava.com/docs/reference/), with typed resource services, OAuth 2.0, automatic token refresh, retries, rate limiting, and dependency-injection integration.

[Documentation](https://emmorts.github.io/StravaSDK/) · [NuGet](https://www.nuget.org/packages/StravaSDK) · [API reference](https://emmorts.github.io/StravaSDK/api/)

## Install

```bash
dotnet add package StravaSDK
```

StravaSDK targets `net10.0`.

## Make your first request

Create a Strava API application and obtain an access token. Keep the token in an environment variable or secret manager, not in source control.

```csharp
using StravaSDK;

using var strava = new StravaClient(Environment.GetEnvironmentVariable("STRAVA_ACCESS_TOKEN")!);
var athlete = await strava.Athletes.GetAuthenticatedAsync();

Console.WriteLine($"Connected as {athlete.FirstName} {athlete.LastName}");

await foreach (var activity in strava.Activities.ListAllAsync(perPage: 50))
{
    Console.WriteLine($"{activity.StartDate:d}: {activity.Name} ({activity.Distance / 1000:0.00} km)");
}
```

`StravaClient` includes retries, backoff, rate-limit protection, and tolerant JSON deserialization out of the box—no DI container or logging setup required.

## Dependency injection, OAuth & multi-athlete refresh

For web apps and background services, register a thread-safe singleton `IStravaClient` from `IConfiguration` or options, plug in your persistent `ITokenStore` (including scoped EF Core stores), and bind requests to any user with `WithTokenKey`:

```csharp
builder.Services
    .AddStrava(builder.Configuration.GetSection("Strava"))
    .UseTokenStore<DatabaseTokenStore>(ServiceLifetime.Scoped);
```

```csharp
// In an endpoint or service — IStravaClient is a thread-safe singleton:
var userClient = strava.WithTokenKey($"athlete:{userId}");
var athlete = await userClient.Athletes.GetAuthenticatedAsync(ct);
```

Expired or near-expiring tokens are refreshed and persisted automatically before requests are sent, with shared client-side rate limiting across all derived clients.

## Resource services

`IStravaClient` groups the API into `Activities`, `Athletes`, `Clubs`, `Gear`, `OAuth`, `Routes`, `Segments`, `SegmentEfforts`, `Subscriptions`, and `Uploads`, plus `Tokens` (`ITokenManager`) and `RateLimits` (`RateLimitState`).

## Documentation

The documentation follows [Diátaxis](https://diataxis.fr/):

- [Get started](https://emmorts.github.io/StravaSDK/tutorials/getting-started/) — a guided first application.
- [How-to guides](https://emmorts.github.io/StravaSDK/how-to/) — OAuth, persistent tokens, multi-athlete clients, pagination, streams, uploads, webhooks, resilience, and errors.
- [Explanation](https://emmorts.github.io/StravaSDK/explanation/) — architecture, authentication, request processing, and serialization.
- [Reference](https://emmorts.github.io/StravaSDK/reference/) — options, service coverage, model conventions, and exceptions.
- [API reference](https://emmorts.github.io/StravaSDK/api/) — generated from C# XML documentation comments.

## Build the documentation

Prerequisites: .NET 10, Python 3, [mise](https://mise.jdx.dev/), and Bash.

```bash
mise install
./docs/build.sh
./docs/build.sh --serve
```

The build compiles the library, generates API Markdown, renders branded PlantUML diagrams, and runs Zensical in strict mode.

## Contribute

See [the documentation contributor guide](https://emmorts.github.io/StravaSDK/contributing/documentation/) for the site layout and checks. Library changes should include XML comments for every public API and updates to affected guides.

## License

MIT. Strava is a trademark of Strava, Inc. This project is not affiliated with or endorsed by Strava.
