---
title: Export a route
description: Save Strava route data as GPX or TCX using response streams.
---

# Export a route

Use the stream export methods for GPX and TCX files. They return the response body without JSON deserialization.

## Save GPX

```csharp
await using Stream response = await strava.Routes.ExportRouteAsGpxStreamAsync(
    routeId,
    cancellationToken);
await using FileStream output = File.Create("route.gpx");

await response.CopyToAsync(output, cancellationToken);
```

## Save TCX

```csharp
await using Stream response = await strava.Routes.ExportRouteAsTcxStreamAsync(
    routeId,
    cancellationToken);
await using FileStream output = File.Create("route.tcx");

await response.CopyToAsync(output, cancellationToken);
```

Disposing the response stream also releases the underlying HTTP response. A 204 response becomes `Stream.Null`, which produces an empty output file.

Private routes require `read_all`. The route ID must identify a route visible to the authenticated athlete.

!!! warning "Prefer stream exports"
    `ExportRouteAsGpxAsync` and `ExportRouteAsTcxAsync` return strings through the SDK's JSON response pipeline. GPX and TCX are XML formats, so the stream overloads are the appropriate choice for real Strava responses.

To inspect route geometry without exporting a file, use `GetRouteStreamsAsync`. Route streams contain distance, latitude/longitude, and altitude data; see [Work with streams](work-with-streams.md).
