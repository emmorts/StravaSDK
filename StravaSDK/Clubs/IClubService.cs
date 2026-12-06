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
    /// <param name="page">The page number to return.</param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of summary club representations.</returns>
    Task<IList<SummaryClub>?> GetAthleteClubsAsync(int page = 1, int perPage = 30, CancellationToken cancellationToken = default);
}
