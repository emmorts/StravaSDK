using System.Globalization;
using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK.Athletes;

/// <summary>
/// Service for retrieving and updating athlete data.
/// </summary>
/// <param name="configuration">The Strava client configuration.</param>
/// <param name="stravaHttpClient">The HTTP client for making requests to the Strava API.</param>
public sealed class AthleteService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : StravaService<AthleteService>(configuration, stravaHttpClient), IAthleteService
{
    /// <inheritdoc />
    public Task<DetailedAthlete?> GetAuthenticatedAthleteAsync(CancellationToken cancellationToken = default)
    {
        return HttpClient.GetAsync<DetailedAthlete>("athlete", cancellationToken);
    }

    /// <inheritdoc />
    public Task<Zones?> GetAthleteZonesAsync(CancellationToken cancellationToken = default)
    {
        return HttpClient.GetAsync<Zones>("athlete/zones", cancellationToken);
    }

    /// <inheritdoc />
    public Task<ActivityStats?> GetAthleteStatsAsync(long athleteId, CancellationToken cancellationToken = default)
    {
        return HttpClient.GetAsync<ActivityStats>($"athletes/{athleteId}/stats", cancellationToken);
    }

    /// <inheritdoc />
    public async Task<DetailedAthlete?> UpdateAthleteAsync(UpdateableAthlete updateableAthlete, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(updateableAthlete);
        if (updateableAthlete.Weight is not decimal weight)
        {
            throw new ArgumentException("Weight is required by the Strava API.", nameof(updateableAthlete));
        }

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(weight.ToString(CultureInfo.InvariantCulture)), "weight");

        return await HttpClient.PutAsync<DetailedAthlete>("athlete", content, cancellationToken);
    }
}
