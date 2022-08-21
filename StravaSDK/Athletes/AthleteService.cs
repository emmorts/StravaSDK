using StravaSDK.Athletes.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK.Athletes;

public sealed class AthleteService : StravaService<AthleteService>, IAthleteService
{
    public AthleteService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient) 
        : base(configuration, stravaHttpClient)
    {
    }
    
    public Task<DetailedAthlete?> GetAuthenticatedAthlete(CancellationToken cancellationToken)
    {
        return HttpClient.GetAsync<DetailedAthlete>("athlete", cancellationToken);
    }
}