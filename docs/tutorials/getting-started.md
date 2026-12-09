---
title: Get started with StravaSDK
description: Install StravaSDK, create a client, and read athlete and activity data from a console application.
---

# Get started with StravaSDK

In this tutorial, you will create a console application that reads the authenticated athlete's profile and lists their activities. You will start with a standalone `StravaClient` and a static access token so the first example requires no dependency-injection container, HTTP callback, or token store.

## Prerequisites

- The [.NET 10 SDK](https://dotnet.microsoft.com/download).
- A [Strava API application](https://www.strava.com/settings/api) and its access token.
- A token with `activity:read` for visible activities. Add `activity:read_all` if the application must read activities visible only to the athlete.

Strava access tokens expire. Static-token usage in this tutorial does not refresh expired tokens; [Authenticate with OAuth](../how-to/authenticate-with-oauth.md) covers automatic refresh and long-running applications.

## Create the application

```bash
dotnet new console --name StravaQuickstart
cd StravaQuickstart
dotnet add package StravaSDK
```

Set the token for the current shell:

```bash
export STRAVA_ACCESS_TOKEN="your-access-token"
```

On PowerShell, use `$env:STRAVA_ACCESS_TOKEN = "your-access-token"`. Do not commit the token or print it in logs.

## Create the client and read data

Replace `Program.cs` with:

```csharp
using StravaSDK;

var accessToken = Environment.GetEnvironmentVariable("STRAVA_ACCESS_TOKEN")
    ?? throw new InvalidOperationException("Set STRAVA_ACCESS_TOKEN.");

using var strava = new StravaClient(accessToken);

var athlete = await strava.Athletes.GetAuthenticatedAsync();
Console.WriteLine($"Connected as {athlete.FirstName} {athlete.LastName}");

await foreach (var activity in strava.Activities.ListAllAsync(perPage: 50))
{
    Console.WriteLine(
        $"{activity.StartDate:d}: {activity.Name} — " +
        $"{activity.Distance / 1000:0.00} km, " +
        $"{TimeSpan.FromSeconds(activity.MovingTime):hh\\:mm\\:ss}");
}
```

`StravaClient` includes retries, exponential backoff, local rate-limit protection, and resilient JSON deserialization by default. HTTP and API failures throw a [typed exception](../reference/exceptions.md).

`ListAllAsync` requests pages until Strava returns an empty or short page. Distance is in metres and moving time is in seconds. Pass a `CancellationToken` to stop early.

Run the application:

```bash
dotnet run
```

You should see the athlete's name followed by activity names, distances, and moving times. A `StravaUnauthorizedException` usually means the token is expired or invalid. A `StravaForbiddenException` can indicate that the athlete did not grant the required scope.

## Next steps

- [Exchange an OAuth authorization code and refresh tokens](../how-to/authenticate-with-oauth.md).
- [Store tokens across restarts](../how-to/store-tokens.md).
- [Support multiple athletes or explicit tokens](../how-to/override-access-tokens.md).
- [Control pagination and date filters](../how-to/paginate-activities.md).
- [Read activity time series](../how-to/work-with-streams.md).
- [Handle API and refresh failures](../how-to/handle-errors.md).
