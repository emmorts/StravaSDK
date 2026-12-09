using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Common;
using StravaSDK.Routes.Models;

namespace StravaSDK.Routes;

/// <summary>
/// Service for interacting with route endpoints.
/// </summary>
/// <param name="httpClient">The HTTP client for making requests to the Strava API.</param>
public sealed class RouteService(IStravaHttpClient httpClient) : IRouteService
{
    private readonly IStravaHttpClient _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

    /// <inheritdoc />
    public async Task<Route> GetAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        var route = await _httpClient.GetAsync<Route>($"routes/{id}", cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(route, nameof(GetAsync));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Route>> ListForAthleteAsync(
        long athleteId,
        int page = 1,
        int perPage = 30,
        CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(athleteId, nameof(athleteId));
        ValidationHelper.ValidatePaginationParameters(page, perPage);

        var queryParams = new List<string>();
        if (page != 1)
            queryParams.Add($"page={page}");
        if (perPage != 30)
            queryParams.Add($"per_page={perPage}");

        var queryString = queryParams.Count > 0 ? $"?{string.Join("&", queryParams)}" : string.Empty;
        return await _httpClient.GetAsync<List<Route>>($"athletes/{athleteId}/routes{queryString}", cancellationToken).ConfigureAwait(false) ?? [];
    }

    /// <inheritdoc />
    public Task<string> ExportGpxAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        return _httpClient.GetStringAsync($"routes/{id}/export_gpx", cancellationToken);
    }

    /// <inheritdoc />
    public Task<Stream> ExportGpxStreamAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        return _httpClient.GetStreamAsync($"routes/{id}/export_gpx", cancellationToken);
    }

    /// <inheritdoc />
    public Task<string> ExportTcxAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        return _httpClient.GetStringAsync($"routes/{id}/export_tcx", cancellationToken);
    }

    /// <inheritdoc />
    public Task<Stream> ExportTcxStreamAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        return _httpClient.GetStreamAsync($"routes/{id}/export_tcx", cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ActivityStreams> GetStreamsAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        var streams = await _httpClient.GetAsync<ActivityStreams>($"routes/{id}/streams", cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(streams, nameof(GetStreamsAsync));
    }
}
