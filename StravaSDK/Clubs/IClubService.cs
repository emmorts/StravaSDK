using StravaSDK.Clubs.Models;

namespace StravaSDK.Clubs;

/// <summary>
/// Service for managing clubs.
/// </summary>
public interface IClubService : IStravaService<ClubService>
{
    /// <summary>
    /// Returns a given club using its identifier.
    /// </summary>
    /// <param name="id">The identifier of the club.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detailed representation of a club.</returns>
    Task<DetailedClub?> GetClubAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a list of the clubs whose membership includes the authenticated athlete.
    /// </summary>
    /// <param name="page">The page number to return. Defaults to 1.</param>
    /// <param name="perPage">The number of items per page. Defaults to 30; maximum is 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of summary club representations.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="page"/> is less than 1, or <paramref name="perPage"/> is less than 1 or greater than 200.</exception>
    Task<IList<SummaryClub>?> GetAthleteClubsAsync(int page = 1, int perPage = 30, CancellationToken cancellationToken = default);
}
