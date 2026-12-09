---
title: Authenticate with OAuth
description: Request Strava scopes, exchange an authorization code, refresh tokens, and revoke access with StravaSDK.
---

# Authenticate with OAuth

Use OAuth when an application acts on behalf of an athlete. The application redirects the athlete to Strava, receives an authorization code at its callback, exchanges that code for tokens, and stores the result.

## Register OAuth services

```csharp
using Microsoft.Extensions.DependencyInjection;
using StravaSDK;

var services = new ServiceCollection();
services.AddStrava(options =>
{
    options.ClientId = Environment.GetEnvironmentVariable("STRAVA_CLIENT_ID");
    options.ClientSecret = Environment.GetEnvironmentVariable("STRAVA_CLIENT_SECRET");
    options.RedirectUri = "https://app.example.com/auth/strava/callback";
});
```

You can also bind directly from configuration with `services.AddStrava(configuration.GetSection("Strava"))` or instantiate `new StravaClient(new StravaClientOptions { ... })` outside DI.

`AddStrava` defaults to `MemoryTokenStore`, which is suitable for local development but loses tokens on restart. [Persist tokens](store-tokens.md) before deploying to production.

## Request only required scopes

Create an unpredictable `state` value, associate it with the user's login session, and include it in the authorization URL:

```csharp
using System.Security.Cryptography;
using StravaSDK.OAuth.Models;

var state = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
// Persist state in the authenticated application session before redirecting.

var scopes = Scope.ActivityRead | Scope.ActivityReadAll | Scope.ProfileReadAll;
Uri authorizationUri = strava.OAuth.GetAuthorizationUri(scopes, state);
// Redirect the user's browser to authorizationUri.
```

| Scope | Grants |
| --- | --- |
| `Scope.Read` | Public segments, routes, profiles, posts, events, club feeds, and leaderboards |
| `Scope.ReadAll` | Private routes, segments, and events in addition to public data |
| `Scope.ProfileReadAll` | Full profile data regardless of profile visibility |
| `Scope.ProfileWrite` | Profile weight updates and starring segments |
| `Scope.ActivityRead` | Activities visible to Everyone or Followers, excluding privacy-zone data |
| `Scope.ActivityReadAll` | `ActivityRead` access plus Only Me activities and privacy-zone data |
| `Scope.ActivityWrite` | Create manual activities and uploads; edit visible activities |

Strava lets the athlete decline individual requested scopes. Check the granted `Scope` value after the callback instead of assuming every requested scope was granted.

## Exchange the authorization code

At the callback, reject an `error=access_denied` response, validate that the returned `state` exactly matches the stored value, and then exchange the short-lived, single-use code:

```csharp
var response = await strava.OAuth.ExchangeCodeAsync(
    code,
    tokenKey: $"athlete:{userId}",
    cancellationToken: cancellationToken);
```

When `storeToken` is `true` (the default), `ExchangeCodeAsync` automatically stores the resulting `OAuthToken` in `strava.Tokens` (`ITokenManager`). If `tokenKey` is omitted, it uses the key bound via `strava.WithTokenKey(...)`, `StravaClientOptions.DefaultTokenKey`, or `StravaClientOptions.ClientId`. Pass `storeToken: false` if you prefer to store the response yourself.

`GetTokenResponse` contains the access token, refresh token, `ExpiresAt` (Unix seconds) and `ExpiresAtUtc` (`DateTimeOffset`), granted scopes, and athlete summary. Store tokens through `ITokenManager` (`strava.Tokens`), not directly through `ITokenStore`, so the manager clears stale refresh failures and coordinates concurrent updates.

The next data-API request made through `strava` (or `strava.WithTokenKey($"athlete:{userId}")`) retrieves and refreshes this token automatically. Without a stored or seeded token, managed requests throw `TokenNotFoundException`.

## Refresh tokens

No explicit refresh call is needed during normal use. Before each managed request, the SDK:

1. reads the token stored under the active token key;
2. returns it when it is valid and more than five minutes from expiration;
3. otherwise refreshes it and stores the complete response;
4. coalesces concurrent refreshes for the same key and refresh mode.

Strava can rotate the refresh token on every refresh. Always persist the newest response; the SDK does this automatically when using `ITokenManager`. To force a refresh, call:

```csharp
string accessToken = await strava.Tokens.RefreshTokenAsync(tokenKey, cancellationToken);
```

A terminal refresh failure, such as an invalid grant, removes the stored token and throws `TokenRefreshException`. The athlete must authorize again. Other refresh failures also use `TokenRefreshException`, but leave the stored token in place.

For an existing access/refresh token pair, seed the managed store through options:

```csharp
services.AddStrava(options =>
{
    options.ClientId = Environment.GetEnvironmentVariable("STRAVA_CLIENT_ID");
    options.ClientSecret = Environment.GetEnvironmentVariable("STRAVA_CLIENT_SECRET");
    options.AccessToken = Environment.GetEnvironmentVariable("STRAVA_ACCESS_TOKEN");
    options.RefreshToken = Environment.GetEnvironmentVariable("STRAVA_REFRESH_TOKEN");
    options.ExpiresAt = DateTimeOffset.Parse(Environment.GetEnvironmentVariable("STRAVA_EXPIRES_AT")!);
});
```

The store is seeded on the first request under `DefaultTokenKey` (or `ClientId` when omitted). Set `ExpiresAt` to the original expiration timestamp.

## Revoke access

```csharp
await strava.OAuth.RevokeTokenAsync(
    refreshToken,
    isRefreshToken: true,
    cancellationToken: cancellationToken);
await strava.Tokens.RemoveTokenAsync(tokenKey, cancellationToken);
```

`RevokeTokenAsync` authenticates with HTTP Basic client credentials. Revoking either token revokes the associated token pair. `DeauthorizeAsync` is the legacy alternative; Strava plans to retire that endpoint on June 1, 2027.

See [Strava's authentication documentation](https://developers.strava.com/docs/authentication) for the OAuth contract and [Authentication in StravaSDK](../explanation/authentication.md) for credential precedence.
