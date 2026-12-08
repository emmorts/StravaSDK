using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.Routes.Models;
using StravaSDK.Activities.Models;
using StravaSDK.Common;

namespace StravaSDK.Routes;

/// <summary>
/// Service for interacting with route endpoints.
/// </summary>
public class RouteService : StravaService<RouteService>, IRouteService
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RouteService"/> class.
    /// </summary>
    /// <param name="configuration">The Strava client configuration.</param>
    /// <param name="stravaHttpClient">The HTTP client for making requests to the Strava API.</param>
    public RouteService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient) 
        : base(configuration, stravaHttpClient)
    {
    }

    /// <inheritdoc />
    public async Task<Route?> GetRouteByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await HttpClient.GetAsync<Route>($"routes/{id}", cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Route[]> GetRoutesByAthleteIdAsync(long athleteId, int page = 1, int perPage = 30, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(athleteId, nameof(athleteId));
        ValidationHelper.ValidatePaginationParameters(page, perPage);
        var queryParams = new List<string>();
        
        if (page != 1)
            queryParams.Add($"page={page}");
        
        if (perPage != 30)
            queryParams.Add($"per_page={perPage}");
        
        var queryString = queryParams.Count > 0 ? $"?{string.Join("&", queryParams)}" : string.Empty;
        
        var result = await HttpClient.GetAsync<Route[]>($"athletes/{athleteId}/routes{queryString}", cancellationToken);
        
        return result ?? [];
    }

    /// <inheritdoc />
    public async Task<string> ExportRouteAsGpxAsync(long id, CancellationToken cancellationToken = default)
    {
        var result = await HttpClient.GetAsync<string>($"routes/{id}/export_gpx", cancellationToken);
        
        return result ?? string.Empty;
    }

    /// <inheritdoc />
    public async Task<Stream> ExportRouteAsGpxStreamAsync(long id, CancellationToken cancellationToken = default)
    {
        return await HttpClient.GetStreamAsync($"routes/{id}/export_gpx", cancellationToken);
    }

    /// <inheritdoc />
    public async Task<string> ExportRouteAsTcxAsync(long id, CancellationToken cancellationToken = default)
    {
        var result = await HttpClient.GetAsync<string>($"routes/{id}/export_tcx", cancellationToken);
        
        return result ?? string.Empty;
    }

    /// <inheritdoc />
    public async Task<Stream> ExportRouteAsTcxStreamAsync(long id, CancellationToken cancellationToken = default)
    {
        return await HttpClient.GetStreamAsync($"routes/{id}/export_tcx", cancellationToken);
    }

    /// <inheritdoc />
    public async Task<ActivityStreams?> GetRouteStreamsAsync(long id, CancellationToken cancellationToken = default)
    {
        return await HttpClient.GetAsync<ActivityStreams>($"routes/{id}/streams", cancellationToken);
    }
}