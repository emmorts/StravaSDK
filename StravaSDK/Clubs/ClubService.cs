using StravaSDK.Clients;
using StravaSDK.Clubs.Models;
using StravaSDK.Common;

namespace StravaSDK.Clubs;

/// <summary>
/// Service for retrieving Strava clubs.
/// </summary>
/// <param name="httpClient">The HTTP client for making requests to the Strava API.</param>
public sealed class ClubService(IStravaHttpClient httpClient) : IClubService
{
    private readonly IStravaHttpClient _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

    /// <inheritdoc />
    public async Task<DetailedClub> GetAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        var club = await _httpClient.GetAsync<DetailedClub>($"clubs/{id}", cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(club, nameof(GetAsync));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SummaryClub>> ListAsync(int page = 1, int perPage = 30, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidatePaginationParameters(page, perPage);
        var url = $"athlete/clubs?page={page}&per_page={perPage}";
        return await _httpClient.GetAsync<List<SummaryClub>>(url, cancellationToken).ConfigureAwait(false) ?? [];
    }
}
