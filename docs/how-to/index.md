---
title: How-to guides
description: Task-focused instructions for authentication, API resources, resilience, and errors.
---

# How-to guides

These guides assume StravaSDK is installed and focus on one task at a time.

## Authentication

- [Authenticate with OAuth](authenticate-with-oauth.md): request scopes, exchange a code, refresh, and revoke tokens.
- [Persist tokens](store-tokens.md): replace the in-memory store and understand token keys.
- [Multi-athlete and explicit tokens](override-access-tokens.md): bind derived clients to a token key or explicit access token.

## Resources

- [Paginate activities](paginate-activities.md): request pages or stream all results with date filters.
- [Work with streams](work-with-streams.md): select and inspect activity time series.
- [Upload activities](upload-activities.md): upload a file and poll its processing status.
- [Export routes](export-routes.md): save GPX or TCX content safely.
- [Manage webhooks](manage-webhooks.md): validate a callback and manage a subscription.

## Operations

- [Configure resilience](configure-resilience.md): set retry and client-side rate-limit behavior.
- [Handle errors](handle-errors.md): catch HTTP, throttling, and token exceptions.
