---
title: Service coverage
description: Operations exposed by each StravaSDK resource service and their important defaults.
---

# Service coverage

All data services are available through `IStravaClient`. Every network operation is asynchronous. Cancellation tokens default to `CancellationToken.None` except where the generated signature says otherwise.

## Activities

| Method | Operation | Important behavior |
| --- | --- | --- |
| `ListActivitiesAsync` | List authenticated athlete activities | `page=1`, `perPage=30`; maximum 200; optional Unix-time filters |
| `GetAllActivitiesAsync` | Enumerate all activity pages | Stops on null, empty, or short page |
| `GetActivityAsync` | Get one detailed activity | Optional `includeAllEfforts`; activity read scopes apply |
| `GetActivityStreamAsync` | Get activity time series | Common-stream and explicit-key overloads |
| `CreateActivityAsync` | Create a manual activity | Form encoded; requires `activity:write` |
| `UpdateActivityAsync` | Update an owned activity | JSON body; requires `activity:write` |
| `GetActivityLapsAsync` | List activity laps | Activity read scopes apply |
| `GetActivityZonesAsync` | List activity zones | Strava subscriber feature; activity read scopes apply |
| `GetActivityCommentsAsync` | List comments | Supports page and cursor parameters |
| `GetActivityKudoersAsync` | List athletes who gave kudos | `page=1`, `perPage=30` |

Only Me activities require `activity:read_all`; Everyone and Followers activities require `activity:read`. Updates to Only Me activities also require `activity:read_all`.

## Athletes

| Method | Operation | Important behavior |
| --- | --- | --- |
| `GetAuthenticatedAthleteAsync` | Get the current athlete | Full details require `profile:read_all` |
| `GetAthleteZonesAsync` | Get heart-rate and power zones | Requires `profile:read_all` |
| `GetAthleteStatsAsync` | Get athlete activity totals | Returns only Everyone-visible activity totals |
| `UpdateAthleteAsync` | Update athlete weight | Multipart form; weight is required |

## Clubs

| Method | Operation | Important behavior |
| --- | --- | --- |
| `GetClubAsync` | Get one club | Returns detailed club representation |
| `GetAthleteClubsAsync` | List current athlete clubs | `page=1`, `perPage=30`; maximum 200 |

## Gear

`GetGearAsync` retrieves detailed equipment by its non-empty string identifier, such as a Strava bike or shoe ID.

## Routes

| Method | Operation | Important behavior |
| --- | --- | --- |
| `GetRouteByIdAsync` | Get one route | Private routes require `read_all` |
| `GetRoutesByAthleteIdAsync` | List an athlete's routes | `page=1`, `perPage=30`; returns an empty array for an empty response |
| `ExportRouteAsGpxStreamAsync` | Export GPX | Recommended GPX export path |
| `ExportRouteAsTcxStreamAsync` | Export TCX | Recommended TCX export path |
| `ExportRouteAsGpxAsync` / `ExportRouteAsTcxAsync` | Export through JSON string deserialization | Prefer the stream overloads for XML responses |
| `GetRouteStreamsAsync` | Get route geometry | Distance, latitude/longitude, and altitude |

## Segments

| Method | Operation | Important behavior |
| --- | --- | --- |
| `GetSegmentAsync` | Get one segment | Returns detailed segment representation |
| `GetSegmentStreamsAsync` | Get segment time series | Only distance, latitude/longitude, and altitude |
| `ExploreSegmentsAsync` | Find segments in bounds | Four decimal bounds; activity type `running` or `riding`; categories 0–5 |
| `GetStarredSegmentsAsync` | List current athlete's starred segments | `page=1`, `perPage=30` |
| `StarSegmentAsync` | Star or unstar a segment | Form encoded; requires `profile:write` |

## Segment efforts

| Method | Operation | Important behavior |
| --- | --- | --- |
| `ListSegmentEffortsAsync` | List efforts for a segment | Optional local start/end dates; `perPage=30`, maximum 200 |
| `GetSegmentEffortAsync` | Get one effort | Returns detailed effort representation |
| `GetSegmentEffortStreamsAsync` | Get effort time series | Supports activity stream types |

## Uploads

| Method | Operation | Important behavior |
| --- | --- | --- |
| `CreateUploadAsync` | Upload an activity file | Multipart; requires `activity:write`; stream bodies are not retried |
| `GetUploadAsync` | Get processing status | Poll until an activity ID or error is present |

## OAuth

| Method | Operation |
| --- | --- |
| `GetRequestAccessUri` | Build an authorization URL with scopes and optional state |
| `GetTokenAsync` | Exchange an authorization code for a token pair |
| `RefreshTokenAsync` | Exchange a refresh token for a new token pair |
| `RevokeTokenAsync` | Revoke an access or refresh token using HTTP Basic client credentials |
| `DeauthorizeAsync` | Legacy deauthorization endpoint, supported by Strava until June 1, 2027 |

OAuth methods require an `IOAuth2Configuration`; the static-token-only registration is not sufficient.

## Subscriptions

| Method | Operation |
| --- | --- |
| `CreateSubscriptionAsync` | Create and validate a push subscription; returns its ID |
| `ListSubscriptionsAsync` | List active push subscriptions |
| `DeleteSubscriptionAsync` | Delete a subscription by integer ID |

Subscription methods use OAuth application credentials and require explicit cancellation tokens. Your application implements the callback; see [Manage webhooks](../how-to/manage-webhooks.md).

For exact signatures, model types, parameters, and validation exceptions, use the [generated API reference](../api/index.md).
