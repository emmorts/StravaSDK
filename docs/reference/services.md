---
title: Service coverage
description: Operations exposed by each StravaSDK resource service and their important defaults.
---

# Service coverage

All data services are available through `IStravaClient`. Every network operation is asynchronous and accepts an optional `CancellationToken` defaulting to `CancellationToken.None`. Single-item endpoints return non-null models (throwing `StravaException` on an unexpected empty body); list endpoints return non-null `IReadOnlyList<T>` (returning an empty list on `204 No Content` or an empty body).

## Activities (`strava.Activities`)

| Method | Operation | Important behavior |
| --- | --- | --- |
| `ListAsync` | List authenticated athlete activities | `page=1`, `perPage=30`; maximum 200; optional `DateTimeOffset?` `before`/`after` filters |
| `ListAllAsync` | Enumerate all activity pages | Stops on empty or short page; optional `DateTimeOffset?` `before`/`after` filters |
| `GetAsync` | Get one detailed activity | Optional `includeAllEfforts = null`; activity read scopes apply |
| `GetStreamsAsync` | Get activity time series | Common-stream and explicit-key overloads |
| `CreateAsync` | Create a manual activity | Form encoded; requires `activity:write` |
| `UpdateAsync` | Update an owned activity | JSON body; requires `activity:write` |
| `GetLapsAsync` | List activity laps | Activity read scopes apply |
| `GetZonesAsync` | List activity zones | Strava subscriber feature; activity read scopes apply |
| `GetCommentsAsync` | List comments | Supports page and cursor parameters |
| `GetKudoersAsync` | List athletes who gave kudos | `page=1`, `perPage=30` |

Only Me activities require `activity:read_all`; Everyone and Followers activities require `activity:read`. Updates to Only Me activities also require `activity:read_all`.

## Athletes (`strava.Athletes`)

| Method | Operation | Important behavior |
| --- | --- | --- |
| `GetAuthenticatedAsync` | Get the current athlete | Full details require `profile:read_all` |
| `GetZonesAsync` | Get heart-rate and power zones | Requires `profile:read_all` |
| `GetStatsAsync` | Get athlete activity totals | Returns only Everyone-visible activity totals |
| `UpdateAsync` | Update athlete via request model | Multipart form; weight is required |
| `UpdateWeightAsync` | Update athlete weight in kg | Convenience wrapper around `UpdateAsync` |

## Clubs (`strava.Clubs`)

| Method | Operation | Important behavior |
| --- | --- | --- |
| `GetAsync` | Get one club | Returns detailed club representation |
| `ListAsync` | List current athlete clubs | `page=1`, `perPage=30`; maximum 200 |

## Gear (`strava.Gear`)

`GetAsync` retrieves detailed equipment by its non-empty string identifier, such as a Strava bike or shoe ID.

## Routes (`strava.Routes`)

| Method | Operation | Important behavior |
| --- | --- | --- |
| `GetAsync` | Get one route | Private routes require `read_all` |
| `ListForAthleteAsync` | List an athlete's routes | `page=1`, `perPage=30`; returns `IReadOnlyList<Route>` |
| `ExportGpxAsync` / `ExportGpxStreamAsync` | Export GPX | Raw XML string or response stream |
| `ExportTcxAsync` / `ExportTcxStreamAsync` | Export TCX | Raw XML string or response stream |
| `GetStreamsAsync` | Get route geometry | Distance, latitude/longitude, and altitude |

## Segments (`strava.Segments`)

| Method | Operation | Important behavior |
| --- | --- | --- |
| `GetAsync` | Get one segment | Returns detailed segment representation |
| `GetStreamsAsync` | Get segment time series | Only distance, latitude/longitude, and altitude |
| `ExploreAsync` | Find segments in bounds | `Coordinates` `southWest`/`northEast` (or `ExploreSegmentsRequest`); activity type `running` or `riding`; categories 0–5 |
| `ListStarredAsync` | List current athlete's starred segments | `page=1`, `perPage=30` |
| `StarAsync` | Star or unstar a segment | Form encoded; requires `profile:write` |

## Segment efforts (`strava.SegmentEfforts`)

| Method | Operation | Important behavior |
| --- | --- | --- |
| `ListAsync` | List efforts for a segment | Optional local start/end dates; `perPage=30`, maximum 200 |
| `GetAsync` | Get one effort | Returns detailed effort representation |
| `GetStreamsAsync` | Get effort time series | Supports activity stream types |

## Uploads (`strava.Uploads`)

| Method | Operation | Important behavior |
| --- | --- | --- |
| `CreateAsync` | Upload an activity file | Multipart; requires `activity:write`; stream bodies are not retried |
| `GetAsync` | Get processing status | Returns current upload status and activity ID or error |
| `WaitForCompletionAsync` | Poll until complete | Defaults to 2s interval / 60s timeout; throws `StravaException` on upload error |
| `CreateAndWaitAsync` | Upload and wait for completion | Uploads and polls until `ActivityId` is assigned |

## OAuth (`strava.OAuth`)

| Method | Operation |
| --- | --- |
| `GetAuthorizationUri` | Build an authorization URL with scopes and optional state |
| `ExchangeCodeAsync` | Exchange an authorization code for a token pair and optionally store it via `ITokenManager` |
| `RefreshTokenAsync` | Exchange a refresh token for a new token pair |
| `RevokeTokenAsync` | Revoke an access or refresh token using HTTP Basic client credentials |
| `DeauthorizeAsync` | Legacy deauthorization endpoint, supported by Strava until June 1, 2027 |

OAuth methods require `ClientId` and `ClientSecret` (and `RedirectUri` for `GetAuthorizationUri`).

## Subscriptions (`strava.Subscriptions`)

| Method | Operation |
| --- | --- |
| `CreateAsync` | Create and validate a push subscription; returns its ID |
| `ListAsync` | List active push subscriptions |
| `DeleteAsync` | Delete a subscription by integer ID |

Subscription methods use OAuth application credentials (`ClientId` and `ClientSecret`). Your application implements the callback; see [Manage webhooks](../how-to/manage-webhooks.md).

For exact signatures, model types, parameters, and validation exceptions, use the [generated API reference](../api/index.md).
