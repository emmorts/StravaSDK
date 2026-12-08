using StravaSDK.Activities;
using StravaSDK.Athletes;
using StravaSDK.Clubs;
using StravaSDK.Gear;
using StravaSDK.OAuth;
using StravaSDK.Routes;
using StravaSDK.Segments;
using StravaSDK.Subscriptions;
using StravaSDK.Uploads;

namespace StravaSDK;

/// <summary>
/// Aggregates every Strava API service behind a single entry point.
/// </summary>
/// <remarks>
/// Services use the OAuth2 scopes granted to the access token the client is configured with;
/// a request that needs a scope the token does not hold fails with a forbidden error.
/// </remarks>
public interface IStravaClient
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
    /// Gets the service for clubs and club activities.
    /// </summary>
    IClubService Clubs { get; }

    /// <summary>
    /// Gets the service for gear (bikes and shoes).
    /// </summary>
    IGearService Gear { get; }

    /// <summary>
    /// Gets the service for the OAuth2 token endpoint.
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
}
