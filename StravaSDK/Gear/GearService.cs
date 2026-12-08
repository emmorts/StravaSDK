using StravaSDK.Clients;
using StravaSDK.Common;
using StravaSDK.Configuration;
using StravaSDK.Gear.Models;

namespace StravaSDK.Gear;

/// <summary>
/// Service for retrieving gear.
/// </summary>
/// <param name="configuration">The Strava client configuration.</param>
/// <param name="stravaHttpClient">The HTTP client for making requests to the Strava API.</param>
public sealed class GearService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : StravaService<GearService>(configuration, stravaHttpClient), IGearService
{
    /// <inheritdoc />
    public Task<DetailedGear?> GetGearAsync(string id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateNotNullOrWhiteSpace(id, nameof(id));
        return HttpClient.GetAsync<DetailedGear>($"gear/{id}", cancellationToken);
    }
}
