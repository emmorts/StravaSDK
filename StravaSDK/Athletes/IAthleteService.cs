using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;

namespace StravaSDK.Athletes;

/// <summary>
/// Service for retrieving and updating athlete data.
/// </summary>
public interface IAthleteService
{
    /// <summary>
    /// Returns the currently authenticated athlete.
    /// Tokens with <c>profile:read_all</c> receive a detailed representation; others receive a summary representation.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The currently authenticated athlete.</returns>
    Task<DetailedAthlete> GetAuthenticatedAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the authenticated athlete's heart rate and power zones. Requires the <c>profile:read_all</c> scope.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The athlete's heart rate and power zones.</returns>
    Task<Zones> GetZonesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the activity stats of an athlete. Only includes activities set to Everyone visibility.
    /// </summary>
    /// <param name="athleteId">The identifier of the athlete. Must match the authenticated athlete.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The athlete's activity stats.</returns>
    Task<ActivityStats> GetStatsAsync(long athleteId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the currently authenticated athlete. Requires the <c>profile:write</c> scope.
    /// </summary>
    /// <param name="request">The athlete updates. Weight in kilograms is required.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated athlete representation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="request"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when <see cref="UpdateableAthlete.Weight"/> is not set.</exception>
    Task<DetailedAthlete> UpdateAsync(UpdateableAthlete request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the currently authenticated athlete's weight in kilograms. Requires the <c>profile:write</c> scope.
    /// </summary>
    /// <param name="weightKg">The athlete's weight in kilograms.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated athlete representation.</returns>
    Task<DetailedAthlete> UpdateWeightAsync(decimal weightKg, CancellationToken cancellationToken = default);
}
