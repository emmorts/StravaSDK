---
title: Paginate activities
description: Request explicit activity pages or enumerate every activity with date filters and cancellation.
---

# Paginate activities

`IActivityService` offers explicit pages and an async sequence that requests pages as needed.

## Request one page

```csharp
IReadOnlyList<SummaryActivity> activities = await strava.Activities.ListAsync(
    page: 2,
    perPage: 50,
    cancellationToken: cancellationToken);
```

`page` starts at 1. `perPage` must be between 1 and 200 and defaults to 30. The service throws `ArgumentOutOfRangeException` for values outside those bounds. An empty `204 No Content` or empty body returns an empty list.

Use explicit pages when a user interface displays page controls or when your application persists a page cursor. This library does not provide a continuation token for activity pages.

## Enumerate all matching activities

```csharp
await foreach (var activity in strava.Activities
                   .ListAllAsync(perPage: 100, cancellationToken: cancellationToken))
{
    await ProcessActivityAsync(activity, cancellationToken);
}
```

The sequence starts at page 1 and stops when Strava returns no items or fewer than `perPage` items. A full final page causes one additional request that returns the empty page. Processing is lazy: the next page is not requested until the current page has been enumerated.

Cancellation stops both enumeration and the in-flight HTTP request. Passing a very large `perPage` reduces request count but increases response size and memory use; choose a value that fits the processing workload and Strava's limits.

## Filter by time

`before` and `after` accept `DateTimeOffset?` values:

```csharp
var after = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
var before = after.AddMonths(1);

await foreach (var activity in strava.Activities.ListAllAsync(
                   before: before,
                   after: after,
                   perPage: 100,
                   cancellationToken: cancellationToken))
{
    Console.WriteLine($"{activity.StartDate:O}: {activity.Name}");
}
```

Strava applies these filters to activity start times according to its API contract.

## Other pagination shapes

Activity comments support the older `page`/`perPage` parameters and the newer `afterCursor`/`pageSize` pair. Prefer the cursor parameters for new code:

```csharp
var comments = await strava.Activities.GetCommentsAsync(
    activityId,
    pageSize: 50,
    afterCursor: cursor,
    cancellationToken: cancellationToken);
```

The SDK returns one comment page; it does not enumerate comment cursors automatically. Clubs, routes, kudoers, starred segments, and segment efforts expose their own page parameters. Check [Service coverage](../reference/services.md) and the generated method documentation before assuming every resource uses the same pagination defaults or limits.
