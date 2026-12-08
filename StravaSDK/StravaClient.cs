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
/// Default implementation of <see cref="IStravaClient"/> that aggregates the registered Strava services.
/// </summary>
/// <param name="activities">The activities service.</param>
/// <param name="athletes">The athletes service.</param>
/// <param name="clubs">The clubs service.</param>
/// <param name="gear">The gear service.</param>
/// <param name="oAuth">The OAuth2 service.</param>
/// <param name="routes">The routes service.</param>
/// <param name="segments">The segments service.</param>
/// <param name="segmentEfforts">The segment efforts service.</param>
/// <param name="subscriptions">The webhook subscriptions service.</param>
/// <param name="uploads">The uploads service.</param>
public class StravaClient(
    IActivityService activities,
    IAthleteService athletes,
    IClubService clubs,
    IGearService gear,
    IOAuthService oAuth,
    IRouteService routes,
    ISegmentService segments,
    ISegmentEffortService segmentEfforts,
    ISubscriptionService subscriptions,
    IUploadService uploads)
    : IStravaClient
{
    /// <inheritdoc />
    public IActivityService Activities { get; } = activities;

    /// <inheritdoc />
    public IAthleteService Athletes { get; } = athletes;

    /// <inheritdoc />
    public IClubService Clubs { get; } = clubs;

    /// <inheritdoc />
    public IGearService Gear { get; } = gear;

    /// <inheritdoc />
    public IOAuthService OAuth { get; } = oAuth;

    /// <inheritdoc />
    public IRouteService Routes { get; } = routes;

    /// <inheritdoc />
    public ISegmentService Segments { get; } = segments;

    /// <inheritdoc />
    public ISegmentEffortService SegmentEfforts { get; } = segmentEfforts;

    /// <inheritdoc />
    public ISubscriptionService Subscriptions { get; } = subscriptions;

    /// <inheritdoc />
    public IUploadService Uploads { get; } = uploads;
}
