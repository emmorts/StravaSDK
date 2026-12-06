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
