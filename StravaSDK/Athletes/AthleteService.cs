using System.Globalization;
using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;
using StravaSDK.Clients;
using StravaSDK.Common;

namespace StravaSDK.Athletes;

/// <summary>
/// Service for retrieving and updating athlete data.
/// </summary>
/// <param name="httpClient">The HTTP client for making requests to the Strava API.</param>
public sealed class AthleteService(IStravaHttpClient httpClient) : IAthleteService
{
    private readonly IStravaHttpClient _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

    /// <inheritdoc />
    public async Task<DetailedAthlete> GetAuthenticatedAsync(CancellationToken cancellationToken = default)
    {
        var athlete = await _httpClient.GetAsync<DetailedAthlete>("athlete", cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(athlete, nameof(GetAuthenticatedAsync));
    }

    /// <inheritdoc />
    public async Task<Zones> GetZonesAsync(CancellationToken cancellationToken = default)
    {
        var zones = await _httpClient.GetAsync<Zones>("athlete/zones", cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(zones, nameof(GetZonesAsync));
    }

    /// <inheritdoc />
    public async Task<ActivityStats> GetStatsAsync(long athleteId, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(athleteId, nameof(athleteId));
        var stats = await _httpClient.GetAsync<ActivityStats>($"athletes/{athleteId}/stats", cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(stats, nameof(GetStatsAsync));
    }

    /// <inheritdoc />
    public async Task<DetailedAthlete> UpdateAsync(UpdateableAthlete request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (request.Weight is not decimal weight)
        {
            throw new ArgumentException("Weight is required by the Strava API.", nameof(request));
        }

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(weight.ToString(CultureInfo.InvariantCulture)), "weight");

        var updated = await _httpClient.PutAsync<DetailedAthlete>("athlete", content, cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(updated, nameof(UpdateAsync));
    }

    /// <inheritdoc />
    public Task<DetailedAthlete> UpdateWeightAsync(decimal weightKg, CancellationToken cancellationToken = default) =>
        UpdateAsync(new UpdateableAthlete { Weight = weightKg }, cancellationToken);
}
