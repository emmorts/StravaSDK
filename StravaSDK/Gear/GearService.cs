using StravaSDK.Clients;
using StravaSDK.Common;
using StravaSDK.Gear.Models;

namespace StravaSDK.Gear;

/// <summary>
/// Service for retrieving gear.
/// </summary>
/// <param name="httpClient">The HTTP client for making requests to the Strava API.</param>
public sealed class GearService(IStravaHttpClient httpClient) : IGearService
{
    private readonly IStravaHttpClient _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

    /// <inheritdoc />
    public async Task<DetailedGear> GetAsync(string id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateNotNullOrWhiteSpace(id, nameof(id));
        var gear = await _httpClient.GetAsync<DetailedGear>($"gear/{id}", cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(gear, nameof(GetAsync));
    }
}
