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
    
    public Task<DetailedAthlete?> GetAuthenticatedAthlete(CancellationToken cancellationToken = default)
    {
        return HttpClient.GetAsync<DetailedAthlete>("athlete", cancellationToken);
    }

    public Task<Zones?> GetAthleteZonesAsync(CancellationToken cancellationToken = default)
    {
        return HttpClient.GetAsync<Zones>("athlete/zones", cancellationToken);
    }

    public Task<Stats?> GetAthleteStatsAsync(long athleteId, CancellationToken cancellationToken = default)
    {
        return HttpClient.GetAsync<Stats>($"athletes/{athleteId}/stats", cancellationToken);
    }

    public Task<DetailedAthlete?> UpdateAthleteAsync(UpdateableAthlete updateableAthlete, CancellationToken cancellationToken = default)
    {
        return HttpClient.PutAsync<UpdateableAthlete, DetailedAthlete>("athlete", updateableAthlete, cancellationToken);
    }
}