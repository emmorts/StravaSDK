using StravaSDK.Athletes.Models;
using StravaSDK.Clients;
using StravaSDK.Clubs.Models;
using StravaSDK.Common;
using StravaSDK.Configuration;

namespace StravaSDK.Clubs;

/// <summary>
/// Service for managing clubs.
/// </summary>
public sealed class ClubService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : StravaService<ClubService>(configuration, stravaHttpClient), IClubService
{
    /// <summary>
    /// Returns a given club using its identifier.
    /// </summary>
    /// <param name="id">The identifier of the club.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detailed representation of a club.</returns>
    public Task<DetailedClub?> GetClubAsync(long id, CancellationToken cancellationToken = default)
    {
        return HttpClient.GetAsync<DetailedClub>($"clubs/{id}", cancellationToken);
    }

    /// <summary>
    /// Returns a list of the athletes who are members of a given club.
    /// </summary>
    /// <param name="id">The identifier of the club.</param>
    /// <param name="page">The page number to return.</param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of club athlete representations.</returns>
    public async Task<IList<ClubAthlete>?> GetClubMembersAsync(long id, int page = 1, int perPage = 30, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        ValidationHelper.ValidatePaginationParameters(page, perPage);
        var url = $"clubs/{id}/members?page={page}&per_page={perPage}";
        var result = await HttpClient.GetAsync<List<ClubAthlete>>(url, cancellationToken);
        return result;
    }

    /// <summary>
    /// Returns a list of the administrators of a given club.
    /// </summary>
    /// <param name="id">The identifier of the club.</param>
    /// <param name="page">The page number to return.</param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of summary athlete representations.</returns>
    public async Task<IList<SummaryAthlete>?> GetClubAdminsAsync(long id, int page = 1, int perPage = 30, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        ValidationHelper.ValidatePaginationParameters(page, perPage);
        var url = $"clubs/{id}/admins?page={page}&per_page={perPage}";
        var result = await HttpClient.GetAsync<List<SummaryAthlete>>(url, cancellationToken);
        return result;
    }

    /// <summary>
    /// Retrieve recent activities from members of a specific club. The authenticated athlete must belong to the requested club in order to hit this endpoint. Pagination is supported. Athlete profile visibility is respected for all activities.
    /// </summary>
    /// <param name="id">The identifier of the club.</param>
    /// <param name="page">The page number to return.</param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of activities.</returns>
    public async Task<IList<ClubActivity>?> GetClubActivitiesAsync(long id, int page = 1, int perPage = 30, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        ValidationHelper.ValidatePaginationParameters(page, perPage);
        var url = $"clubs/{id}/activities?page={page}&per_page={perPage}";
        var result = await HttpClient.GetAsync<List<ClubActivity>>(url, cancellationToken);
        return result;
    }

    /// <summary>
    /// Returns a list of the clubs whose membership includes the authenticated athlete.
    /// </summary>
    /// <param name="page">The page number to return.</param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of summary club representations.</returns>
    public async Task<IList<SummaryClub>?> GetAthleteClubsAsync(int page = 1, int perPage = 30, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidatePaginationParameters(page, perPage);
        var url = $"athlete/clubs?page={page}&per_page={perPage}";
        var result = await HttpClient.GetAsync<List<SummaryClub>>(url, cancellationToken);
        return result;
    }
}