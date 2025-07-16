using StravaSDK.Athletes.Models;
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
    /// Returns a list of the athletes who are members of a given club.
    /// </summary>
    /// <param name="id">The identifier of the club.</param>
    /// <param name="page">The page number to return.</param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of club athlete representations.</returns>
    Task<IList<ClubAthlete>?> GetClubMembersAsync(long id, int page = 1, int perPage = 30, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a list of the administrators of a given club.
    /// </summary>
    /// <param name="id">The identifier of the club.</param>
    /// <param name="page">The page number to return.</param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of summary athlete representations.</returns>
    Task<IList<SummaryAthlete>?> GetClubAdminsAsync(long id, int page = 1, int perPage = 30, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieve recent activities from members of a specific club. The authenticated athlete must belong to the requested club in order to hit this endpoint. Pagination is supported. Athlete profile visibility is respected for all activities.
    /// </summary>
    /// <param name="id">The identifier of the club.</param>
    /// <param name="page">The page number to return.</param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of activities.</returns>
    Task<IList<ClubActivity>?> GetClubActivitiesAsync(long id, int page = 1, int perPage = 30, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a list of the clubs whose membership includes the authenticated athlete.
    /// </summary>
    /// <param name="page">The page number to return.</param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of summary club representations.</returns>
    Task<IList<SummaryClub>?> GetAthleteClubsAsync(int page = 1, int perPage = 30, CancellationToken cancellationToken = default);
}