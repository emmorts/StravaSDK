---
title: Export a route
description: Export Strava route data as GPX or TCX strings or response streams.
---

# Export a route

`IRouteService` provides both string and stream methods for exporting routes as GPX or TCX XML.

## Save GPX or TCX to a file

```csharp
await using Stream response = await strava.Routes.ExportGpxStreamAsync(
    routeId,
    cancellationToken);
await using FileStream output = File.Create("route.gpx");

await response.CopyToAsync(output, cancellationToken);
```

For TCX, call `ExportTcxStreamAsync`:

```csharp
await using Stream response = await strava.Routes.ExportTcxStreamAsync(
    routeId,
    cancellationToken);
await using FileStream output = File.Create("route.tcx");

await response.CopyToAsync(output, cancellationToken);
```

Disposing the response stream also releases the underlying HTTP response. A 204 response becomes `Stream.Null`, which produces an empty output file.

## Export as XML string

When you want the raw XML payload in memory, call `ExportGpxAsync` or `ExportTcxAsync`:

```csharp
string gpxXml = await strava.Routes.ExportGpxAsync(routeId, cancellationToken);
```

Both methods read the raw HTTP response string directly without JSON deserialization.

Private routes require `read_all`. The route ID must identify a route visible to the authenticated athlete.

To inspect route geometry without exporting a file, use `GetStreamsAsync`. Route streams contain distance, latitude/longitude, and altitude data; see [Work with streams](work-with-streams.md).
