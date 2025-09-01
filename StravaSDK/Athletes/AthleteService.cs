using StravaSDK.Athletes.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK.Athletes;

public sealed class AthleteService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : StravaService<AthleteService>(configuration, stravaHttpClient), IAthleteService
{
    public Task<DetailedAthlete?> GetAuthenticatedAthleteAsync(CancellationToken cancellationToken = default)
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