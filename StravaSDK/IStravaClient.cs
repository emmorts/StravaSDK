using StravaSDK.Activities;
using StravaSDK.Athletes;
using StravaSDK.Clients;
using StravaSDK.Clubs;
using StravaSDK.Gear;
using StravaSDK.OAuth;
using StravaSDK.Routes;
using StravaSDK.Segments;
using StravaSDK.Subscriptions;
using StravaSDK.TokenManagement;
using StravaSDK.Uploads;

namespace StravaSDK;

/// <summary>
/// Aggregates every Strava API service, token management, and rate-limit state behind a single entry point.
/// </summary>
/// <remarks>
/// Services use the OAuth2 scopes granted to the access token the client is configured with;
/// a request that needs a scope the token does not hold fails with a forbidden error.
/// Use <see cref="WithAccessToken"/> or <see cref="WithTokenKey"/> to create lightweight,
/// thread-safe derived clients bound to another token or athlete key while sharing the same
/// HTTP transport and rate-limit state.
/// </remarks>
public interface IStravaClient : IAsyncDisposable, IDisposable
{
    /// <summary>
    /// Gets the service for activities and activity streams.
    /// </summary>
    IActivityService Activities { get; }

    /// <summary>
    /// Gets the service for athlete profiles, statistics, and zones.
    /// </summary>
    IAthleteService Athletes { get; }

    /// <summary>
    /// Gets the service for clubs.
    /// </summary>
    IClubService Clubs { get; }

    /// <summary>
    /// Gets the service for gear (bikes and shoes).
    /// </summary>
    IGearService Gear { get; }

    /// <summary>
    /// Gets the service for the OAuth2 token and authorization endpoints.
    /// </summary>
    IOAuthService OAuth { get; }

    /// <summary>
    /// Gets the service for routes.
    /// </summary>
    IRouteService Routes { get; }

    /// <summary>
    /// Gets the service for segments.
    /// </summary>
    ISegmentService Segments { get; }

    /// <summary>
    /// Gets the service for segment efforts.
    /// </summary>
    ISegmentEffortService SegmentEfforts { get; }

    /// <summary>
    /// Gets the service for webhook subscriptions.
    /// </summary>
    ISubscriptionService Subscriptions { get; }

    /// <summary>
    /// Gets the service for activity uploads.
    /// </summary>
    IUploadService Uploads { get; }

    /// <summary>
    /// Gets the token manager used for automatic token storage and refresh.
    /// </summary>
    ITokenManager Tokens { get; }

    /// <summary>
    /// Gets the latest Strava server rate-limit state observed from API responses.
    /// </summary>
    RateLimitState RateLimits { get; }

    /// <summary>
    /// Returns a lightweight derived <see cref="IStravaClient"/> bound to an explicit bearer access token.
    /// </summary>
    /// <param name="accessToken">The access token to send with requests made through the derived client.</param>
    /// <returns>A derived client sharing the underlying transport and rate limiters.</returns>
    /// <remarks>
    /// Calling this method does not mutate the current client. Disposing the derived client does not
    /// dispose the parent client or its shared transport.
    /// </remarks>
    IStravaClient WithAccessToken(string accessToken);

    /// <summary>
    /// Returns a lightweight derived <see cref="IStravaClient"/> bound to a specific token key in <see cref="Tokens"/>.
    /// </summary>
    /// <param name="tokenKey">The token key (for example, an athlete ID or user ID) used for token lookup and refresh.</param>
    /// <returns>A derived client sharing the underlying transport and rate limiters.</returns>
    /// <remarks>
    /// Calling this method does not mutate the current client. Requests made through the derived client
    /// automatically look up and refresh the token stored under <paramref name="tokenKey"/>, and
    /// <see cref="IOAuthService.ExchangeCodeAsync"/> defaults to storing tokens under that same key.
    /// </remarks>
    IStravaClient WithTokenKey(string tokenKey);
}
