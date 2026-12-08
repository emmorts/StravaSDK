---
title: Authenticate with OAuth
description: Request Strava scopes, exchange an authorization code, refresh tokens, and revoke access with StravaSDK.
---

# Authenticate with OAuth

Use OAuth when an application acts on behalf of an athlete. The application redirects the athlete to Strava, receives an authorization code at its callback, exchanges that code for tokens, and stores the result.

## Register managed services

```csharp
using Microsoft.Extensions.DependencyInjection;
using StravaSDK;

var services = new ServiceCollection();
services.AddLogging();
services.AddStravaClient(options =>
{
    options.ClientId = Environment.GetEnvironmentVariable("STRAVA_CLIENT_ID");
    options.ClientSecret = Environment.GetEnvironmentVariable("STRAVA_CLIENT_SECRET");
    options.RedirectUri = "https://app.example.com/auth/strava/callback";
});
```

`AddStravaClient` registers token management with `MemoryTokenStore`. This default is suitable for local development, not production restarts. [Install a persistent store](store-tokens.md) before deploying.

!!! warning "Use an OAuth-capable registration"
    `AddStravaClientWithToken` configures a static token only. Its configuration does not support `IOAuthService`, token refresh, or subscription management. Use `AddStravaClient`, `AddStravaClientWithTokenRefresh`, or `AddManagedStravaClient` for those operations.

## Request only required scopes

Create an unpredictable `state` value, associate it with the user's login session, and include it in the authorization URL:

```csharp
using System.Security.Cryptography;
using StravaSDK.OAuth.Models;

var state = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
// Persist state in the authenticated application session before redirecting.

var scopes = Scope.ActivityRead | Scope.ActivityReadAll | Scope.ProfileReadAll;
Uri authorizationUri = strava.OAuth.GetRequestAccessUri(scopes, state);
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

Strava lets the athlete decline individual requested scopes. Check the granted `scope` value after the callback instead of assuming every requested scope was granted.

## Exchange the authorization code

At the callback, reject an `error=access_denied` response, validate that the returned `state` exactly matches the stored value, and then exchange the short-lived, single-use code:

```csharp
using StravaSDK.TokenManagement;

GetTokenResponse response = await strava.OAuth.GetTokenAsync(code, cancellationToken);

await tokenManager.StoreTokenAsync(
    clientId,
    OAuthToken.FromGetTokenResponse(response),
    cancellationToken);
```

Resolve `strava` and `tokenManager` from the same dependency-injection scope. `clientId` must equal the configured OAuth client ID because the managed HTTP client uses that value as its token-store key.

`GetTokenResponse` contains the access token, refresh token, expiration as Unix seconds, granted scopes, and athlete summary. Store the token through `ITokenManager`, not directly through `ITokenStore`, so the manager clears stale refresh failures and coordinates concurrent updates.

The next data-API request retrieves this token automatically. Without a stored or seeded token, managed requests throw `TokenNotFoundException`.

## Refresh tokens

No explicit refresh call is needed during normal use. Before each managed request, the SDK:

1. reads the token stored under the configured client ID;
2. returns it when it is valid and more than five minutes from expiration;
3. otherwise refreshes it and stores the complete response;
4. coalesces concurrent refreshes for the same key and refresh mode.

Strava can rotate the refresh token on every refresh. Always persist the newest response; the SDK does this when using `ITokenManager`. To force a refresh, call:

```csharp
string accessToken = await tokenManager.RefreshTokenAsync(clientId, cancellationToken);
```

A terminal refresh failure, such as an invalid grant, removes the stored token and throws `TokenRefreshException`. The athlete must authorize again. Other refresh failures also use `TokenRefreshException`, but do not necessarily remove the token.

For an existing access/refresh token pair, seed the managed store through configuration:

```csharp
services.AddStravaClientWithTokenRefresh(options =>
{
    options.ClientId = Environment.GetEnvironmentVariable("STRAVA_CLIENT_ID");
    options.ClientSecret = Environment.GetEnvironmentVariable("STRAVA_CLIENT_SECRET");
    options.AccessToken = Environment.GetEnvironmentVariable("STRAVA_ACCESS_TOKEN");
    options.RefreshToken = Environment.GetEnvironmentVariable("STRAVA_REFRESH_TOKEN");
    options.ExpiresAt = long.Parse(Environment.GetEnvironmentVariable("STRAVA_EXPIRES_AT")!);
});
```

The store is seeded on the first request. Set `ExpiresAt` to the original expiration time, not the current time plus `ExpiresIn` at some later restart.

## Revoke access

```csharp
await strava.OAuth.RevokeTokenAsync(
    refreshToken,
    isRefreshToken: true,
    cancellationToken: cancellationToken);
await tokenManager.RemoveTokenAsync(clientId, cancellationToken);
```

`RevokeTokenAsync` authenticates with HTTP Basic client credentials. Revoking either token revokes the associated token pair. `DeauthorizeAsync` is the legacy alternative; Strava plans to retire that endpoint on June 1, 2027.

See [Strava's authentication documentation](https://developers.strava.com/docs/authentication) for the OAuth contract and [Authentication in StravaSDK](../explanation/authentication.md) for credential precedence.
