---
title: Get started with StravaSDK
description: Install StravaSDK, configure an access token, and read athlete and activity data from a console application.
---

# Get started with StravaSDK

In this tutorial, you will create a console application that reads the authenticated athlete's profile and lists their activities. You will use a static access token so the first example does not require an HTTP callback or token store.

## Prerequisites

- The [.NET 10 SDK](https://dotnet.microsoft.com/download).
- A [Strava API application](https://www.strava.com/settings/api) and its access token.
- A token with `activity:read` for visible activities. Add `activity:read_all` if the application must read activities visible only to the athlete.

Strava access tokens expire. The registration used in this tutorial does not refresh them; [token refresh](../how-to/authenticate-with-oauth.md) covers long-running applications.

## Create the application

```bash
dotnet new console --name StravaQuickstart
cd StravaQuickstart
dotnet add package StravaSDK
dotnet add package Microsoft.Extensions.DependencyInjection
dotnet add package Microsoft.Extensions.Logging
```

Set the token for the current shell:

```bash
export STRAVA_ACCESS_TOKEN="your-access-token"
```

On PowerShell, use `$env:STRAVA_ACCESS_TOKEN = "your-access-token"`. Do not commit the token or print it in logs.

## Configure the client

Replace `Program.cs` with:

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
```

`AddStravaClientWithToken` registers `IStravaClient` and its resource services as scoped services. Resolving them from one scope means they share an HTTP client and authentication state.

## Read the athlete profile

Append:

```csharp
var athlete = await strava.Athletes.GetAuthenticatedAthleteAsync();

if (athlete is null)
{
    Console.WriteLine("Strava returned an empty athlete response.");
    return;
}

Console.WriteLine($"Connected as {athlete.FirstName} {athlete.LastName}");
```

The nullable result represents an empty response body. Most HTTP failures throw a [typed exception](../reference/exceptions.md) instead of returning `null`.

## List activities

Append:

```csharp
await foreach (var activity in strava.Activities.GetAllActivitiesAsync(
                   perPage: 50,
                   cancellationToken: CancellationToken.None))
{
    Console.WriteLine(
        $"{activity.StartDate:d}: {activity.Name} — " +
        $"{activity.Distance / 1000:0.00} km, " +
        $"{TimeSpan.FromSeconds(activity.MovingTime):hh\\:mm\\:ss}");
}
```

`GetAllActivitiesAsync` requests pages until Strava returns an empty or short page. Distance is in metres and moving time is in seconds. To stop early, pass a `CancellationToken` or use `WithCancellation` on the async sequence.

Run the application:

```bash
dotnet run
```

You should see the athlete's name followed by activity names, distances, and moving times. A `StravaUnauthorizedException` usually means the token is expired or invalid. A `StravaForbiddenException` can indicate that the athlete did not grant the required scope.

## Next steps

- [Exchange an OAuth authorization code and refresh tokens](../how-to/authenticate-with-oauth.md).
- [Store tokens across restarts](../how-to/store-tokens.md).
- [Control pagination and date filters](../how-to/paginate-activities.md).
- [Read activity time series](../how-to/work-with-streams.md).
- [Handle API and refresh failures](../how-to/handle-errors.md).
