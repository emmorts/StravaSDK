using StravaSDK.Activities;
using StravaSDK.Athletes;
using StravaSDK.OAuth;
using StravaSDK.Subscriptions;

namespace StravaSDK;

public interface IStravaClient
{
    IActivityService Activities { get; }
    IAthleteService Athletes { get; }
    IOAuthService OAuth { get; }
    ISubscriptionService Subscriptions { get; }
}