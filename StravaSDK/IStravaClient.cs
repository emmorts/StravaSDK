using StravaSDK.Activities;
using StravaSDK.Athletes;
using StravaSDK.Clubs;
using StravaSDK.OAuth;
using StravaSDK.Routes;
using StravaSDK.Segments;
using StravaSDK.Subscriptions;
using StravaSDK.Uploads;

namespace StravaSDK;

public interface IStravaClient
{
    IActivityService Activities { get; }
    IAthleteService Athletes { get; }
    IClubService Clubs { get; }
    IOAuthService OAuth { get; }
    IRouteService Routes { get; }
    ISegmentService Segments { get; }
    ISegmentEffortService SegmentEfforts { get; }
    ISubscriptionService Subscriptions { get; }
    IUploadService Uploads { get; }
}