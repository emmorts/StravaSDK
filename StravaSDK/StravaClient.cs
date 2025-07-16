using StravaSDK.Activities;
using StravaSDK.Athletes;
using StravaSDK.Clients;
using StravaSDK.Clubs;
using StravaSDK.Configuration;
using StravaSDK.OAuth;
using StravaSDK.Routes;
using StravaSDK.Segments;
using StravaSDK.Subscriptions;
using StravaSDK.Uploads;

namespace StravaSDK;

public class StravaClient : IStravaClient
{
    private readonly IStravaHttpClient _stravaHttpClient;

    public StravaClient(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    {
        _stravaHttpClient = stravaHttpClient ?? throw new ArgumentNullException(nameof(stravaHttpClient));
        
        if (configuration is ITokenConfiguration tokenConfig && !string.IsNullOrEmpty(tokenConfig.AccessToken))
        {
            stravaHttpClient.SetAccessToken(tokenConfig.AccessToken);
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
        Segments = new SegmentService(configuration, stravaHttpClient);
        SegmentEfforts = new SegmentEffortService(configuration, stravaHttpClient);
        Subscriptions = new SubscriptionService(configuration, stravaHttpClient);
        Uploads = new UploadService(configuration, stravaHttpClient);
    }

    public IActivityService Activities { get; }
    public IAthleteService Athletes { get; }
    public IClubService Clubs { get; }
    public IOAuthService OAuth { get; }
    public IRouteService Routes { get; }
    public ISegmentService Segments { get; }
    public ISegmentEffortService SegmentEfforts { get; }
    public ISubscriptionService Subscriptions { get; }
    public IUploadService Uploads { get; }

    public async ValueTask DisposeAsync()
    {
        await _stravaHttpClient.DisposeAsync();
        
        GC.SuppressFinalize(this);
    }
}