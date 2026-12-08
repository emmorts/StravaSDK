using StravaSDK.Clients;
using StravaSDK.Clubs.Models;
using StravaSDK.Common;
using StravaSDK.Configuration;

namespace StravaSDK.Clubs;

/// <summary>
/// Service for managing clubs.
/// </summary>
/// <param name="configuration">The Strava client configuration.</param>
/// <param name="stravaHttpClient">The HTTP client for making requests to the Strava API.</param>
public sealed class ClubService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : StravaService<ClubService>(configuration, stravaHttpClient), IClubService
{
    /// <inheritdoc />
    public Task<DetailedClub?> GetClubAsync(long id, CancellationToken cancellationToken = default)
    {
        return HttpClient.GetAsync<DetailedClub>($"clubs/{id}", cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IList<SummaryClub>?> GetAthleteClubsAsync(int page = 1, int perPage = 30, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidatePaginationParameters(page, perPage);
        var url = $"athlete/clubs?page={page}&per_page={perPage}";
        var result = await HttpClient.GetAsync<List<SummaryClub>>(url, cancellationToken);
        return result;
    }
}
