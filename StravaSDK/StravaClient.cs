using StravaSDK.Activities;
using StravaSDK.Athletes;
using StravaSDK.Authentication;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK;

public class StravaClient : IStravaClient
{
    private readonly IAuthentication _authentication;
    private readonly IStravaHttpClient _httpClient;
    
    // Services
    private readonly IActivityService _activityService;
    private readonly IAthleteService _athleteService;
    
    public StravaClient(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    {
        _httpClient = stravaHttpClient;
        _httpClient.Configure(configuration);
        
        Activities = new ActivityService(stravaHttpClient);
        Athletes = new AthleteService(stravaHttpClient);
    }

    public IActivityService Activities { get; }
    public IAthleteService Athletes { get; }
}