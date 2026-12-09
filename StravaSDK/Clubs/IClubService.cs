using StravaSDK.Clubs.Models;

namespace StravaSDK.Clubs;

/// <summary>
/// Service for retrieving Strava clubs.
/// </summary>
public interface IClubService
{
    /// <summary>
    /// Returns a club by its identifier.
    /// </summary>
    /// <param name="id">The identifier of the club.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detailed club representation.</returns>
    Task<DetailedClub> GetAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a page of clubs whose membership includes the authenticated athlete.
    /// </summary>
    /// <param name="page">The page number to return. Defaults to 1.</param>
    /// <param name="perPage">The number of items per page. Defaults to 30; maximum is 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of summary club representations, or an empty list when none are returned.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="page"/> is less than 1, or <paramref name="perPage"/> is less than 1 or greater than 200.</exception>
    Task<IReadOnlyList<SummaryClub>> ListAsync(int page = 1, int perPage = 30, CancellationToken cancellationToken = default);
}
