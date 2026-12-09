---
title: Upload an activity file
description: Upload FIT, TCX, GPX, or JSON activity data and wait for Strava processing to complete.
---

# Upload an activity file

Uploading creates a processing job, not necessarily an immediately completed activity. Use `CreateAndWaitAsync` to upload and poll until Strava assigns an activity ID, or call `CreateAsync` and `WaitForCompletionAsync` separately.

## Upload and wait for completion

```csharp
using StravaSDK.Uploads.Models;

await using var file = File.OpenRead("morning-ride.fit");

var request = new CreateUploadRequest
{
    File = file,
    FileName = "morning-ride.fit",
    DataType = DataType.Fit,
    Name = "Morning ride",
    Description = "Uploaded by StravaQuickstart",
    SportType = "Ride",
    ExternalId = "quickstart-morning-ride-2026-12-08"
};

Upload completed = await strava.Uploads.CreateAndWaitAsync(
    request,
    pollInterval: TimeSpan.FromSeconds(2),
    timeout: TimeSpan.FromSeconds(60),
    cancellationToken: cancellationToken);

Console.WriteLine($"Created activity {completed.ActivityId}");
```

The access token needs `activity:write`. `File` and a non-empty `FileName` are required. Supported `DataType` values are `Fit`, `FitGz`, `Tcx`, `TcxGz`, `Gpx`, `GpxGz`, and `Json`.

`SportType` uses Strava's case-sensitive PascalCase sport names, such as `Ride`, `Run`, or `GravelRide`. It overrides sport detection from the file and takes precedence over the legacy `ActivityType` property. Visibility accepts `followers_only` or `only_me`. Activity tags cannot be combined with `Commute` in one request.

`CreateAndWaitAsync` throws `StravaException` if Strava reports an upload processing `Error`, and `TimeoutException` if processing does not complete within `timeout`. A timeout means the local wait ended, not that Strava cancelled processing—reconcile via `GetAsync(upload.Id)` before re-uploading the same file.

## Upload and poll separately

```csharp
Upload accepted = await strava.Uploads.CreateAsync(request, cancellationToken);
// Persist accepted.Id or enqueue background polling...
Upload completed = await strava.Uploads.WaitForCompletionAsync(
    accepted.Id,
    cancellationToken: cancellationToken);
```

Keep the stream readable until `CreateAsync` completes. To retry an upload, open a new stream at the beginning of the file.

## Retry and rate-limit behavior

The resilience handler does not replay streamed or multipart bodies. An upload that encounters a transient network error or retryable HTTP status surfaces the failure without the SDK's normal retries. This prevents resending a consumed stream.

For a manual retry:

1. confirm whether Strava accepted the original upload if the outcome is uncertain;
2. create a fresh `CreateUploadRequest` and file stream;
3. apply your application's idempotency and backoff policy;
4. respect both local and server rate limits.

See [Configure resilience](configure-resilience.md) and [Handle errors](handle-errors.md) for transient failures and throttling.
