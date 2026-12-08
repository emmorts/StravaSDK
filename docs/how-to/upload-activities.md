---
title: Upload an activity file
description: Upload FIT, TCX, GPX, or JSON activity data and poll Strava until processing completes.
---

# Upload an activity file

Uploading creates a processing job, not necessarily a completed activity. Poll the upload until Strava supplies an activity ID or an error.

## Upload a file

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

Upload? upload = await strava.Uploads.CreateUploadAsync(request, cancellationToken);

if (upload is null)
{
    throw new InvalidOperationException("Strava returned an empty upload response.");
}
```

The access token needs `activity:write`. `File` and a non-empty `FileName` are required. Supported `DataType` values are `Fit`, `FitGz`, `Tcx`, `TcxGz`, `Gpx`, `GpxGz`, and `Json`.

`SportType` uses Strava's case-sensitive PascalCase sport names, such as `Ride`, `Run`, or `GravelRide`. It overrides sport detection from the file and takes precedence over the legacy `ActivityType` property. Visibility accepts `followers_only` or `only_me`. Activity tags cannot be combined with `Commute` in one request.

Keep the stream readable until the upload call completes. To retry an upload, open a new stream at the beginning of the file.

## Poll for processing

Use the returned upload ID to check progress with a bounded delay:

```csharp
for (var attempt = 0; attempt < 30; attempt++)
{
    if (upload.ActivityId is long activityId)
    {
        Console.WriteLine($"Created activity {activityId}");
        return;
    }

    if (!string.IsNullOrWhiteSpace(upload.Error))
    {
        throw new InvalidOperationException($"Strava could not process the upload: {upload.Error}");
    }

    await Task.Delay(TimeSpan.FromSeconds(2), cancellationToken);
    upload = await strava.Uploads.GetUploadAsync(upload.Id, cancellationToken)
        ?? throw new InvalidOperationException("Strava returned an empty upload status response.");
}

throw new TimeoutException("The upload was still processing after 60 seconds.");
```

A timeout from this loop means the local wait ended, not that Strava cancelled processing. Reconcile the upload later instead of immediately uploading the same file again.

## Retry and rate-limit behavior

The resilience handler does not replay streamed or multipart bodies. An upload that encounters a transient network error or retryable HTTP status surfaces the failure without the SDK's normal retries. This prevents resending a consumed stream.

For a manual retry:

1. confirm whether Strava accepted the original upload if the outcome is uncertain;
2. create a fresh `CreateUploadRequest` and file stream;
3. apply your application's idempotency and backoff policy;
4. respect both local and server rate limits.

See [Configure resilience](configure-resilience.md) and [Handle errors](handle-errors.md) for transient failures and throttling.
