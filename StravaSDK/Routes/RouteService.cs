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

    /// <summary>
    /// Gets a route by its unique identifier.
    /// Requires read_all scope for private routes.
    /// </summary>
    /// <param name="id">The identifier of the route.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>The route, or null if not found.</returns>
    public async Task<Route?> GetRouteByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        return await HttpClient.GetAsync<Route>($"routes/{id}", cancellationToken);
    }

    /// <summary>
    /// Gets routes created by the specified athlete.
    /// Private routes are filtered out unless requested by a token with read_all scope.
    /// </summary>
    /// <param name="athleteId">The identifier of the athlete. Must match the authenticated athlete.</param>
    /// <param name="page">Page number. Defaults to 1.</param>
    /// <param name="perPage">Number of items per page. Defaults to 30.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>A list of routes created by the athlete.</returns>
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

    /// <summary>
    /// Exports a route as a GPX file.
    /// Requires read_all scope for private routes.
    /// </summary>
    /// <param name="id">The identifier of the route.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>The GPX file contents as a string.</returns>
    public async Task<string> ExportRouteAsGpxAsync(long id, CancellationToken cancellationToken = default)
    {
        var result = await HttpClient.GetAsync<string>($"routes/{id}/export_gpx", cancellationToken);
        
        return result ?? string.Empty;
    }

    /// <summary>
    /// Exports a route as a GPX file and returns it as a stream.
    /// Requires read_all scope for private routes.
    /// </summary>
    /// <param name="id">The identifier of the route.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>The GPX file contents as a stream.</returns>
    public async Task<Stream> ExportRouteAsGpxStreamAsync(long id, CancellationToken cancellationToken = default)
    {
        return await HttpClient.GetStreamAsync($"routes/{id}/export_gpx", cancellationToken);
    }

    /// <summary>
    /// Exports a route as a TCX file.
    /// Requires read_all scope for private routes.
    /// </summary>
    /// <param name="id">The identifier of the route.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>The TCX file contents as a string.</returns>
    public async Task<string> ExportRouteAsTcxAsync(long id, CancellationToken cancellationToken = default)
    {
        var result = await HttpClient.GetAsync<string>($"routes/{id}/export_tcx", cancellationToken);
        
        return result ?? string.Empty;
    }

    /// <summary>
    /// Exports a route as a TCX file and returns it as a stream.
    /// Requires read_all scope for private routes.
    /// </summary>
    /// <param name="id">The identifier of the route.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>The TCX file contents as a stream.</returns>
    public async Task<Stream> ExportRouteAsTcxStreamAsync(long id, CancellationToken cancellationToken = default)
    {
        return await HttpClient.GetStreamAsync($"routes/{id}/export_tcx", cancellationToken);
    }

    /// <summary>
    /// Returns the given route's streams. Requires read_all scope for private routes.
    /// </summary>
    /// <param name="id">The identifier of the route.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>The route's streams (distance, latlng, altitude only).</returns>
    public async Task<ActivityStreams?> GetRouteStreamsAsync(long id, CancellationToken cancellationToken = default)
    {
        return await HttpClient.GetAsync<ActivityStreams>($"routes/{id}/streams", cancellationToken);
    }
}