---
title: Get started with StravaSDK
description: Install StravaSDK, create a client, and read athlete and activity data from a console application.
---

# Get started with StravaSDK

In this tutorial, you will create a console application that reads the authenticated athlete's profile and lists their activities using a standalone `StravaClient`—with no dependency-injection container, HTTP callback, or token store required.

## Prerequisites

- The [.NET 10 SDK](https://dotnet.microsoft.com/download).
- A [Strava API application](https://www.strava.com/settings/api) and an access token.
- The `activity:read` scope for visible activities, or `activity:read_all` if the application must read Only Me activities.

!!! note "About static tokens"
    Strava access tokens expire every six hours. Static-token usage in this tutorial does not refresh expired tokens; see [Authenticate with OAuth](../how-to/authenticate-with-oauth.md) when you are ready for automatic refresh.

## Create the application

```bash
dotnet new console --name StravaQuickstart
cd StravaQuickstart
dotnet add package StravaSDK
```

Set the access token in your current shell (never commit tokens to source control or print them in logs):

=== "Bash"

    ```bash
    export STRAVA_ACCESS_TOKEN="your-access-token"
    ```

=== "PowerShell"

    ```powershell
    $env:STRAVA_ACCESS_TOKEN = "your-access-token"
    ```

## Create the client and read data

Replace `Program.cs` with:

```csharp title="Program.cs"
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

`StravaClient` includes retries, exponential backoff, local rate-limit protection, and resilient JSON deserialization out of the box. HTTP and API failures throw a [typed exception](../reference/exceptions.md).

`ListAllAsync` lazily requests pages until Strava returns an empty or short page. Distance is in metres and moving time is in seconds. Pass a `CancellationToken` to stop early.

Run the application:

```bash
dotnet run
```

You should see the athlete's name followed by activity names, distances, and moving times. A `StravaUnauthorizedException` usually means the token is expired or invalid, while `StravaForbiddenException` indicates a missing OAuth scope.

!!! tip "Moving to production"
    For web apps and background workers, register a thread-safe singleton `IStravaClient` with `services.AddStrava(...)` and plug in a persistent `ITokenStore`. See [Authenticate with OAuth](../how-to/authenticate-with-oauth.md) and [Persist OAuth tokens](../how-to/store-tokens.md).

## Next steps

- [Exchange an OAuth authorization code and refresh tokens](../how-to/authenticate-with-oauth.md).
- [Store tokens across restarts](../how-to/store-tokens.md).
- [Support multiple athletes or explicit tokens](../how-to/override-access-tokens.md).
- [Control pagination and date filters](../how-to/paginate-activities.md).
- [Read activity time series](../how-to/work-with-streams.md).
- [Handle API and refresh failures](../how-to/handle-errors.md).
