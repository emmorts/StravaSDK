---
title: How-to guides
description: Task-focused instructions for authentication, API resources, resilience, and errors.
---

# How-to guides

These task-focused guides assume StravaSDK is installed and show how to solve one real-world goal at a time.

## Authentication & tokens

<div class="doc-grid" markdown>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">OAuth 2.0</div>
<div class="doc-card__title" markdown>[Authenticate with OAuth](authenticate-with-oauth.md)</div>
<p class="doc-card__desc">Request scopes, exchange authorization codes, refresh tokens, and revoke access.</p>
</div>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">Persistence</div>
<div class="doc-card__title" markdown>[Persist tokens](store-tokens.md)</div>
<p class="doc-card__desc">Replace the in-memory store with singleton or scoped storage and handle token rotation.</p>
</div>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">Multi-athlete</div>
<div class="doc-card__title" markdown>[Multi-athlete and explicit tokens](override-access-tokens.md)</div>
<p class="doc-card__desc">Bind lightweight derived clients to a token key or explicit access token.</p>
</div>

</div>

## Resources

<div class="doc-grid" markdown>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">Activities</div>
<div class="doc-card__title" markdown>[Paginate activities](paginate-activities.md)</div>
<p class="doc-card__desc">Request explicit pages or stream all activities with date filters and cancellation.</p>
</div>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">Time series</div>
<div class="doc-card__title" markdown>[Work with streams](work-with-streams.md)</div>
<p class="doc-card__desc">Select streams, read metadata, and convert GPS coordinates.</p>
</div>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">Uploads</div>
<div class="doc-card__title" markdown>[Upload activities](upload-activities.md)</div>
<p class="doc-card__desc">Upload FIT, TCX, GPX, or JSON files and await Strava processing.</p>
</div>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">Routes</div>
<div class="doc-card__title" markdown>[Export routes](export-routes.md)</div>
<p class="doc-card__desc">Export route geometry as GPX or TCX strings or response streams.</p>
</div>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">Webhooks</div>
<div class="doc-card__title" markdown>[Manage webhooks](manage-webhooks.md)</div>
<p class="doc-card__desc">Validate an ASP.NET Core callback endpoint and manage push subscriptions.</p>
</div>

</div>

## Operations

<div class="doc-grid" markdown>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">Resilience</div>
<div class="doc-card__title" markdown>[Configure resilience](configure-resilience.md)</div>
<p class="doc-card__desc">Customize retry backoff, jitter, and local client-side rate limits.</p>
</div>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">Error handling</div>
<div class="doc-card__title" markdown>[Handle errors](handle-errors.md)</div>
<p class="doc-card__desc">Catch HTTP, rate-limit, token, and cancellation exceptions cleanly.</p>
</div>

</div>
