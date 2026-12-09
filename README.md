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

Create a Strava API application and obtain an access token. Keep the token in an environment variable or a secret manager, not in source control.

```csharp
using Microsoft.Extensions.DependencyInjection;
using StravaSDK;

var services = new ServiceCollection();
services.AddLogging();
services.AddStravaClientWithToken(options =>
{
    options.AccessToken = Environment.GetEnvironmentVariable("STRAVA_ACCESS_TOKEN")
        ?? throw new InvalidOperationException("Set STRAVA_ACCESS_TOKEN.");
});

await using var provider = services.BuildServiceProvider();
using var scope = provider.CreateScope();

var strava = scope.ServiceProvider.GetRequiredService<IStravaClient>();
var athlete = await strava.Athletes.GetAuthenticatedAthleteAsync();

Console.WriteLine($"Connected as {athlete?.FirstName} {athlete?.LastName}");

await foreach (var activity in strava.Activities.GetAllActivitiesAsync(perPage: 50))
{
    Console.WriteLine($"{activity.StartDate:d}: {activity.Name} ({activity.Distance / 1000:0.00} km)");
}
```

Reading activities requires an access token with the appropriate activity scope. Use `AddStravaClientWithTokenRefresh` or `AddStravaClient` when tokens must be refreshed automatically.

## Resource services

`IStravaClient` groups the API into `Activities`, `Athletes`, `Clubs`, `Gear`, `OAuth`, `Routes`, `Segments`, `SegmentEfforts`, `Subscriptions`, and `Uploads`. Each resource has a typed interface and response models.

## Documentation

The documentation follows [Diátaxis](https://diataxis.fr/):

- [Get started](https://emmorts.github.io/StravaSDK/tutorials/getting-started/) — a guided first application.
- [How-to guides](https://emmorts.github.io/StravaSDK/how-to/) — OAuth, persistent tokens, pagination, streams, uploads, webhooks, resilience, and errors.
- [Explanation](https://emmorts.github.io/StravaSDK/explanation/) — architecture, authentication, request processing, and serialization.
- [Reference](https://emmorts.github.io/StravaSDK/reference/) — registrations, service coverage, model conventions, and exceptions.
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

See [the documentation contributor guide](docs/contributing/documentation.md) for the site layout and checks. Library changes should include XML comments for every public API and updates to affected guides.

## License

MIT. Strava is a trademark of Strava, Inc. This project is not affiliated with or endorsed by Strava.
