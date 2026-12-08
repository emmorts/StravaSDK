---
title: Serialization
description: How StravaSDK maps Strava JSON, preserves unknown sport types, and recovers from malformed response properties.
---

# Serialization

Strava's API evolves independently of a compiled SDK. The serializer therefore favors returning usable data over rejecting an entire response because one field is unfamiliar or malformed. That choice requires callers to distinguish absent data from parsed values.

## JSON conventions

`StravaJsonOptions` configures `System.Text.Json` with:

- case-insensitive property matching;
- snake-case naming for serialized .NET properties;
- explicit `JsonPropertyName` mappings where models declare them;
- null-value omission when writing;
- numeric values accepted from JSON strings;
- a converter for `[latitude, longitude]` coordinate pairs.

`LatLngJsonConverter` requires exactly two decimal values. Other coordinate shapes cause a JSON conversion failure, which the resilient reader can isolate to that property.

Requests and responses use different wire formats where Strava requires them. Manual activity creation and segment starring use form encoding. Athlete weight updates and uploads use multipart forms. Activity updates use JSON. Null JSON properties are omitted, which supports partial update models.

## Unknown enum and sport values

`TolerantEnumConverter<T>` maps null, empty, and unrecognized values to the enum's `Unknown` member when one exists; otherwise it returns the enum's default value. This lets a response containing a newly introduced value still deserialize.

`SportTypeValue` goes further: it preserves the original `Raw` string and exposes the parsed `Known` activity type. `IsKnown` tells you whether `Known` is meaningful. Preserve `Raw` when round-tripping or displaying a sport that this SDK version does not know.

`Unknown` means the SDK did not recognize the wire value. It does not mean Strava has no sport or stream for the resource.

## Malformed-property recovery

When deserialization throws a `JsonException` with a property path, the resilient reader:

1. logs a warning with the path and offending value;
2. removes that JSON property;
3. retries deserialization;
4. repeats for at most 32 recovery attempts.

The rest of the object survives. The removed property receives its model default, commonly `null`, zero, an empty array, or `Unknown`.

!!! warning "A default can mean recovery failed"
    After recovery, a missing or default property means “not parsed,” not necessarily “absent from Strava's response.” Validate fields required by your business operation and inspect SDK warning logs before treating defaults as measured values.

Malformed JSON that cannot be parsed into a JSON document still throws `JsonException`. The 32-attempt bound prevents pathological responses from causing unbounded recovery work. A response with more than 32 malformed properties fails rather than returning a partially recovered model.

## Error bodies

HTTP error handling separately attempts to deserialize Strava's `Fault`. If that parsing fails, the SDK logs a warning and still throws the status-specific exception with `Fault=null`. Error-body compatibility does not suppress the HTTP failure.

## Application responsibilities

Tolerant deserialization is not a substitute for validation. Applications should:

- check nullable properties before using them;
- check `SportTypeValue.IsKnown` before depending on the enum;
- persist raw identifiers and sport strings when forward compatibility matters;
- monitor malformed-property warnings after SDK or Strava API changes;
- validate critical calculations against required stream counts and units.
