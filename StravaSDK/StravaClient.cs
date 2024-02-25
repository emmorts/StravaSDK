using StravaSDK.Activities;
using StravaSDK.Athletes;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.OAuth;
using StravaSDK.Subscriptions;

namespace StravaSDK;

public class StravaClient : IStravaClient
{
    public StravaClient(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    {
        if (!string.IsNullOrEmpty(configuration.AccessToken))
        {
            stravaHttpClient.SetAccessToken(configuration.AccessToken);
        }
        
        if (configuration is { RequestsPerDay: not null, RequestsPerFifteenMinutes: not null })
        {
            stravaHttpClient.AddRateLimiter(configuration.RequestsPerDay.Value, configuration.RequestsPerFifteenMinutes.Value);
        }
        
        Activities = new ActivityService(configuration, stravaHttpClient);
        Athletes = new AthleteService(configuration, stravaHttpClient);
        OAuth = new OAuthService(configuration, stravaHttpClient);
        Subscriptions = new SubscriptionService(configuration, stravaHttpClient);
    }

    public IActivityService Activities { get; }
    public IAthleteService Athletes { get; }
    public IOAuthService OAuth { get; }
    public ISubscriptionService Subscriptions { get; }
}