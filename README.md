<p align="center">
  <img src="https://raw.githubusercontent.com/emmorts/StravaSDK/main/docs/assets/brand/logo.svg" width="88" alt="StravaSDK route mark">
</p>
<p align="center">
  <a href="https://github.com/emmorts/StravaSDK/actions/workflows/docs.yml"><img src="https://github.com/emmorts/StravaSDK/actions/workflows/docs.yml/badge.svg" alt="Documentation build status"></a>
  <a href="https://github.com/emmorts/StravaSDK/actions/workflows/security.yml"><img src="https://github.com/emmorts/StravaSDK/actions/workflows/security.yml/badge.svg" alt="Secret scanning status"></a>
</p>

# StravaSDK

StravaSDK is a .NET 10 client for the [Strava v3 API](https://developers.strava.com/docs/reference/). It gives you typed access to activities, athletes, segments, uploads, and other Strava resources. It also handles OAuth token refresh, retries, rate limiting, and pagination.

[Documentation](https://emmorts.github.io/StravaSDK/) · [NuGet](https://www.nuget.org/packages/StravaSDK) · [API reference](https://emmorts.github.io/StravaSDK/api/)

## Install

```bash
dotnet add package StravaSDK
```

StravaSDK targets .NET 10.

## Quick start

Set `STRAVA_ACCESS_TOKEN` to an access token from your Strava API application, then read the current athlete and their activities:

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

Keep access tokens in environment variables or a secret manager, not in source control.

## Dependency injection

For web apps and background services, register the client from your application configuration:

```csharp
builder.Services.AddStrava(builder.Configuration.GetSection("Strava"));
```

With managed OAuth configuration, the client refreshes tokens automatically. Add a persistent `ITokenStore` to keep tokens across restarts, and use `WithTokenKey` when your app works on behalf of multiple athletes.

The client also supports activity and route streams, file uploads, webhooks, and typed HTTP exceptions.

## Documentation

- [Getting started](https://emmorts.github.io/StravaSDK/tutorials/getting-started/): build a small console app.
- [How-to guides](https://emmorts.github.io/StravaSDK/how-to/): set up OAuth, token storage, multi-athlete clients, uploads, webhooks, and error handling.
- [Reference](https://emmorts.github.io/StravaSDK/reference/): check configuration options, model conventions, and exceptions.
- [API reference](https://emmorts.github.io/StravaSDK/api/): browse the full public API, generated from the C# XML comments.

## Contributing

See the [documentation contributor guide](https://emmorts.github.io/StravaSDK/contributing/documentation/) for the site layout and checks. Public API changes should include XML comments and updates to the affected guides.

## License

MIT. Strava is a trademark of Strava, Inc. This project is not affiliated with or endorsed by Strava.
