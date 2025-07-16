using StravaSDK.Activities;
using StravaSDK.Athletes;
using StravaSDK.Clients;
using StravaSDK.Clubs;
using StravaSDK.Configuration;
using StravaSDK.OAuth;
using StravaSDK.Routes;
using StravaSDK.Subscriptions;
using StravaSDK.Uploads;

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
        Clubs = new ClubService(configuration, stravaHttpClient);
        OAuth = new OAuthService(configuration, stravaHttpClient);
        Routes = new RouteService(configuration, stravaHttpClient);
        Subscriptions = new SubscriptionService(configuration, stravaHttpClient);
        Uploads = new UploadService(configuration, stravaHttpClient);
    }

    public IActivityService Activities { get; }
    public IAthleteService Athletes { get; }
    public IClubService Clubs { get; }
    public IOAuthService OAuth { get; }
    public IRouteService Routes { get; }
    public ISubscriptionService Subscriptions { get; }
    public IUploadService Uploads { get; }
}