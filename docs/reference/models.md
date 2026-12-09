---
title: Model conventions
description: Identifier, unit, date, nullability, and stream conventions used by StravaSDK models.
---

# Model conventions

## Identifiers

Activity and athlete IDs are `long` (`Int64`). Selected activity, athlete, club, route, and upload models also expose Strava's `id_str` representation. Prefer the string form at boundaries that cannot represent 64-bit integers safely, such as a JavaScript `number` without a safe-integer check.

The JSON reader accepts numeric IDs encoded as JSON strings as well as JSON numbers. Upload and route models already expose string identifiers where Strava supplies them.

## Units

Unless a specific API page says otherwise, models follow Strava's units:

| Measurement | Unit |
| --- | --- |
| Distance and elevation | Metres |
| Moving and elapsed time | Seconds |
| Speed and smooth velocity | Metres per second |
| Heart rate | Beats per minute |
| Cadence | Revolutions per minute |
| Power | Watts |
| Temperature | Degrees Celsius |
| Grade | Percent |
| Coordinates | Decimal degrees in `[latitude, longitude]` order |
| Energy | Kilojoules for work; kilocalories for calories where named |
| Expiration timestamps | `DateTimeOffset` on `OAuthToken.ExpiresAt` and `StravaClientOptions.ExpiresAt`; Unix seconds on raw Strava JSON responses (`GetTokenResponse`, `RefreshTokenResponse`, which also expose `ExpiresAtUtc`) |

XML documentation on each property states its unit where the Strava contract establishes it.

## Dates and times

`StartDate` is the activity's UTC start time. `StartDateLocal` is its local wall time, accompanied by `Timezone` on applicable models. `CreateActivityRequest.StartDateLocal` is serialized without a UTC offset.

`SegmentEfforts.ListAsync` formats local date filters with a literal `Z` suffix and does not convert `DateTime.Kind`. Supply the values intended for Strava rather than assuming an implicit local-to-UTC conversion.

`OAuthToken.ExpiresAt` and `StravaClientOptions.ExpiresAt` are `DateTimeOffset` values. `IsNearExpiration` becomes true five minutes before expiration.

## Nullable responses and properties

Single-item service methods return non-null models and throw `StravaException` if Strava returns an unexpected empty response body; list methods return an empty `IReadOnlyList<T>`. Non-success HTTP statuses throw typed `StravaHttpException` subclasses. Individual model properties are nullable when Strava can omit them, when access scopes limit them, or when the SDK could not parse a value during resilient deserialization.

Do not interpret a missing value as a measured zero. This matters especially for heart rate, power, location, and optional athlete profile fields.

## Activity and sport types

`ActivityType` contains known sports and an `Unknown` fallback. `SportTypeValue` preserves both the raw wire string and its known `ActivityType` interpretation. Check `IsKnown` before relying on the known value; `Raw` retains a newly introduced Strava sport even when the SDK has no matching enum member.

## Streams

`ActivityStreams` groups nullable stream properties. Each `DataStream<T>` contains `Data`, `OriginalSize`, `Resolution`, and `SeriesType`. Stream element types and units are documented on the concrete classes.

See [Work with streams](../how-to/work-with-streams.md) for selection and processing, and [Serialization](../explanation/serialization.md) for malformed-property recovery.
