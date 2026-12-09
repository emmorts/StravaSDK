---
title: Exception reference
description: StravaSDK exception hierarchy, HTTP status mappings, and rate-limit distinctions.
---

# Exception reference

`StravaException` is the base for SDK-defined HTTP, token, empty-response, and upload-processing exceptions. OAuth response, subscription, and scope exceptions have separate hierarchies, so catch the specific types your operation can produce.

## HTTP exceptions

`StravaHttpException` adds `StatusCode` and an optional `Fault`. The response handler maps statuses as follows:

| HTTP status | Exception |
| --- | --- |
| 400 Bad Request | `StravaBadRequestException` |
| 401 Unauthorized | `StravaUnauthorizedException` |
| 403 Forbidden | `StravaForbiddenException` |
| 404 Not Found | `StravaNotFoundException` |
| 413 Payload Too Large | `StravaPayloadTooLargeException` |
| 429 Too Many Requests | `StravaRateLimitExceededException` |
| 500 Internal Server Error | `StravaServerException` |
| 503 Service Unavailable | `StravaServiceUnavailableException` |
| Any other non-success status | `StravaHttpErrorException` |

The resilience handler retries 429, 502, 503, and 504 before this mapping sees the final response. Exhausted 502 and 504 responses therefore use `StravaHttpErrorException`.

`StravaRateLimitExceededException.IsClientSideThrottled` distinguishes the source:

| Value | Meaning |
| --- | --- |
| `true` | A local fixed-window limiter rejected the request before HTTP send |
| `false` | Strava returned HTTP 429 after the SDK's retry handling |

## Token exceptions

| Exception | Meaning |
| --- | --- |
| `TokenNotFoundException` | No token exists for the requested token-store key |
| `TokenRefreshException` | Refresh failed; inspect the message and inner exception for terminal invalid grants versus transient failures |

Both derive from `StravaException`, not `StravaHttpException`.

## Other exceptions

| Exception | Meaning |
| --- | --- |
| `StravaTokenException` | Strava returned an empty token exchange or refresh response |
| `UnrecognizedScopeException` | A `Scope` flags value has no known Strava wire representation |
| `SubscriptionException` | Strava returned an empty subscription response |

Standard .NET exceptions report caller errors: `ArgumentNullException` for required objects, `ArgumentException` for malformed strings or collections, `ArgumentOutOfRangeException` for IDs, pages, categories, and enum values outside accepted ranges, and `InvalidOperationException` for a registration that does not support the requested OAuth or refresh operation. The generated method documentation identifies the validations applied by each service.

See [Handle errors](../how-to/handle-errors.md) for a complete catch pattern.
