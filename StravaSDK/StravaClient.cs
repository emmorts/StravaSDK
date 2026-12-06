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
    public IActivityService Activities { get; } = activities;
    public IAthleteService Athletes { get; } = athletes;
    public IClubService Clubs { get; } = clubs;
    public IGearService Gear { get; } = gear;
    public IOAuthService OAuth { get; } = oAuth;
    public IRouteService Routes { get; } = routes;
    public ISegmentService Segments { get; } = segments;
    public ISegmentEffortService SegmentEfforts { get; } = segmentEfforts;
    public ISubscriptionService Subscriptions { get; } = subscriptions;
    public IUploadService Uploads { get; } = uploads;
}
