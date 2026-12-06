using StravaSDK.Clients;
using StravaSDK.Common;
using StravaSDK.Configuration;
using StravaSDK.Gear.Models;

namespace StravaSDK.Gear;

/// <summary>
/// Service for retrieving gear.
/// </summary>
public sealed class GearService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : StravaService<GearService>(configuration, stravaHttpClient), IGearService
{
    /// <summary>
    /// Returns the gear with the given identifier.
    /// </summary>
    /// <param name="id">The identifier of the gear.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detailed gear representation.</returns>
    public Task<DetailedGear?> GetGearAsync(string id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateNotNullOrWhiteSpace(id, nameof(id));
        return HttpClient.GetAsync<DetailedGear>($"gear/{id}", cancellationToken);
    }
}
