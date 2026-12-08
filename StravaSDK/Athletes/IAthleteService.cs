using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;

namespace StravaSDK.Athletes;

/// <summary>
/// Service for retrieving and updating athlete data.
/// </summary>
public interface IAthleteService : IStravaService<AthleteService>
{
    /// <summary>
    /// Returns the currently authenticated athlete. Tokens with profile:read_all scope will receive a detailed athlete representation; all others will receive a summary representation.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Currently authenticated athlete.</returns>
    Task<DetailedAthlete?> GetAuthenticatedAthleteAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the authenticated athlete's heart rate and power zones. Requires profile:read_all scope.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The athlete's heart rate and power zones.</returns>
    Task<Zones?> GetAthleteZonesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the activity stats of an athlete. Only includes activities set to Everyone visibility.
    /// </summary>
    /// <param name="athleteId">The identifier of the athlete. Must match the authenticated athlete.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The athlete's activity stats.</returns>
    Task<ActivityStats?> GetAthleteStatsAsync(long athleteId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update the currently authenticated athlete. Requires profile:write scope.
    /// </summary>
    /// <param name="updateableAthlete">The athlete updates. A weight in kilograms is required.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated athlete representation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="updateableAthlete"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when <see cref="UpdateableAthlete.Weight"/> is not set.</exception>
    Task<DetailedAthlete?> UpdateAthleteAsync(UpdateableAthlete updateableAthlete, CancellationToken cancellationToken = default);
}