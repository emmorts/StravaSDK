---
title: Work with activity streams
description: Select Strava time-series streams, inspect returned data, and convert GPS coordinates with StravaSDK.
---

# Work with activity streams

Streams contain time-series samples for an activity, segment, segment effort, or route. Availability depends on the resource, recording device, athlete privacy, and granted scopes.

## Request common activity streams

```csharp
ActivityStreams? streams = await strava.Activities.GetActivityStreamAsync(
    activityId,
    cancellationToken);
```

This overload requests time, distance, latitude/longitude, altitude, heart rate, and power. Every property on `ActivityStreams` is nullable. Check for the stream you need instead of assuming the device recorded it or Strava returned it.

## Select streams explicitly

```csharp
ActivityStreams? streams = await strava.Activities.GetActivityStreamAsync(
    activityId,
    new[] { StreamType.Time, StreamType.Distance, StreamType.Heartrate },
    cancellationToken);

if (streams?.Time?.Data is { } times && streams.Distance?.Data is { } distances)
{
    foreach (var (elapsedSeconds, distanceMetres) in times.Zip(distances))
    {
        Console.WriteLine($"{elapsedSeconds}s: {distanceMetres / 1000:0.000}km");
    }
}
```

The `keys` collection must not be empty or contain `StreamType.Unknown`. Activity and segment-effort requests accept activity stream types. Segment and route streams are limited to distance, latitude/longitude, and altitude.

`Zip` stops at the shorter input. Use index-based processing if your application must detect unequal sample counts explicitly.

## Read stream metadata

Every concrete stream inherits `DataStream<T>`:

| Property | Meaning |
| --- | --- |
| `Data` | Samples in a stream-specific numeric, Boolean, or coordinate type |
| `OriginalSize` | Number of samples Strava reports for the original stream |
| `Resolution` | Low, medium, or high resolution when known |
| `SeriesType` | Whether samples are indexed by time or distance when known |

Common numeric units are seconds for time, metres for distance and altitude, metres per second for smooth velocity, revolutions per minute for cadence, beats per minute for heart rate, watts for power, degrees Celsius for temperature, and percent for smooth grade.

## Convert GPS samples

```csharp
using StravaSDK.Common;
using StravaSDK.Extensions;

if (streams?.LatLng is { } coordinatesStream)
{
    IReadOnlyList<Coordinates> coordinates = coordinatesStream.GetAsCoordinates();
    foreach (Coordinates point in coordinates)
    {
        Console.WriteLine($"{point.Latitude}, {point.Longitude}");
        await ProcessPointAsync(point, cancellationToken);
    }
}
```

Each `Coordinates` value contains latitude and longitude in decimal degrees. The extension throws if the stream's `Data` is null; normal deserialized stream data is initialized by the model.

## Inspect available streams

`ActivityStreamsExtensions` provides:

- `GetAvailableStreamTypes()` to list non-null streams;
- `HasStreamType(type)` to test one stream;
- `GetDataCount()` to get the first non-empty stream's sample count;
- `IsEmpty()` to test whether no streams were returned;
- `GetStreamsSummary()` for diagnostic text.

`GetDataCount()` assumes streams have equal lengths. Use the individual `Data.Count` values when that distinction matters.

`StreamHelper` also defines common, GPS, elevation, performance, and velocity presets. The generated API reference lists every preset and supported `StreamType` query value.
