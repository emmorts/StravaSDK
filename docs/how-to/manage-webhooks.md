---
title: Manage webhook subscriptions
description: Validate a Strava webhook callback and create, list, or delete a subscription with StravaSDK.
---

# Manage webhook subscriptions

A push subscription lets Strava notify your application about supported activity and athlete changes. The SDK manages subscriptions; your web application owns the callback endpoint and event processing.

## Prepare the callback

Before creating a subscription, expose a public HTTPS callback that responds to Strava's validation GET within two seconds:

1. require `hub.mode=subscribe`;
2. compare `hub.verify_token` with the secret value you will pass to `CreateSubscriptionAsync`;
3. return HTTP 200 with JSON containing the exact `hub.challenge` value;
4. reject invalid validation requests.

An ASP.NET Core minimal endpoint can use this shape:

```csharp
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

app.MapGet("/strava/webhook", (HttpRequest request, IConfiguration configuration) =>
{
    if (request.Query["hub.mode"] != "subscribe" ||
        request.Query["hub.verify_token"] != configuration["Strava:VerifyToken"])
    {
        return Results.Unauthorized();
    }

    return Results.Json(new Dictionary<string, string>
    {
        ["hub.challenge"] = request.Query["hub.challenge"].ToString()
    });
});
```

Store the verification token in application configuration or a secret manager. The callback must be reachable from Strava; a development tunnel can provide a public HTTPS address for local testing.

The same endpoint receives event POST requests. Acknowledge valid events with HTTP 200 within two seconds and put durable processing on a background queue. Strava retries delivery up to three total attempts when it does not receive 200. Do not perform slow API backfills before acknowledging the event.

## Create a subscription

Use an OAuth-capable registration such as `AddStravaClient` or `AddManagedStravaClient`:

```csharp
var subscriptionId = await strava.Subscriptions.CreateSubscriptionAsync(
    callbackUrl: "https://app.example.com/strava/webhook",
    verifyToken: configuration["Strava:VerifyToken"]
        ?? throw new InvalidOperationException("Configure Strava:VerifyToken."),
    cancellationToken: cancellationToken);
```

The callback URL can be at most 255 characters. Strava validates it before completing subscription creation. An application can have one active subscription, which receives supported events for all athletes who authorized that application.

`AddStravaClientWithToken` does not provide the OAuth configuration required by the subscription service.

## List and delete subscriptions

```csharp
IEnumerable<Subscription> subscriptions =
    await strava.Subscriptions.ListSubscriptionsAsync(cancellationToken);

foreach (Subscription subscription in subscriptions)
{
    Console.WriteLine($"{subscription.Id}: {subscription.CallbackUrl}");
}
```

Delete the active subscription when replacing its callback or retiring the application:

```csharp
await strava.Subscriptions.DeleteSubscriptionAsync(subscriptionId, cancellationToken);
```

Subscription creation, listing, and deletion authenticate with the configured OAuth client ID and secret, not an athlete access token. Event visibility still depends on each athlete's granted activity scopes. Strava recommends `activity:read` for activity webhooks; Only Me activities require `activity:read_all`.

See [Strava's webhook guide](https://developers.strava.com/docs/webhooks) for event fields, privacy behavior, and delivery requirements.
