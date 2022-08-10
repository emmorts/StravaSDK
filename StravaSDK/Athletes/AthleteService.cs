using StravaSDK.Athletes.Models;
using StravaSDK.Clients;

namespace StravaSDK.Athletes;

public class AthleteService : IAthleteService
{
    private readonly IStravaHttpClient _client;
    
    public AthleteService(IStravaHttpClient stravaHttpClient)
    {
        _client = stravaHttpClient;
    }
    
    public Task<DetailedAthlete> GetAuthenticatedAthlete(CancellationToken cancellationToken)
    {
        return _client.GetAsync<DetailedAthlete>("athlete", cancellationToken);
    }
}