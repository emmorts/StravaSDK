---
title: Explanation
description: The design and behavior behind StravaSDK's client, authentication, request pipeline, and serialization.
---

# Explanation

Background and architectural context explaining why StravaSDK works the way it does.

<div class="doc-grid" markdown>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">Design</div>
<div class="doc-card__title" markdown>[Architecture](architecture.md)</div>
<p class="doc-card__desc">Service composition, standalone vs. DI lifetimes, and shared transport state.</p>
</div>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">Credentials</div>
<div class="doc-card__title" markdown>[Authentication](authentication.md)</div>
<p class="doc-card__desc">Configuration modes, token storage, proactive refresh, and credential precedence.</p>
</div>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">HTTP lifecycle</div>
<div class="doc-card__title" markdown>[Request pipeline](request-pipeline.md)</div>
<p class="doc-card__desc">Local throttling, retries, fault mapping, streaming, and OpenTelemetry counters.</p>
</div>

<div class="doc-card" markdown>
<div class="doc-card__eyebrow">JSON &amp; units</div>
<div class="doc-card__title" markdown>[Serialization](serialization.md)</div>
<p class="doc-card__desc">64-bit identifiers, tolerant enums, and malformed-property recovery.</p>
</div>

</div>
