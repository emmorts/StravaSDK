using StravaSDK.Routes.Models;
using StravaSDK.Activities.Models;

namespace StravaSDK.Routes;

/// <summary>
/// Service for interacting with route endpoints.
/// </summary>
public interface IRouteService
{
    /// <summary>
    /// Gets a route by its unique identifier.
    /// Requires read_all scope for private routes.
    /// </summary>
    /// <param name="id">The identifier of the route.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>The route, or null if not found.</returns>
    Task<Route?> GetRouteByIdAsync(long id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets routes created by the specified athlete.
    /// Private routes are filtered out unless requested by a token with read_all scope.
    /// </summary>
    /// <param name="athleteId">The identifier of the athlete. Must match the authenticated athlete.</param>
    /// <param name="page">Page number. Defaults to 1.</param>
    /// <param name="perPage">Number of items per page. Defaults to 30; maximum is 200.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>A list of routes created by the athlete.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="athleteId"/> is not greater than zero, <paramref name="page"/> is less than 1, or <paramref name="perPage"/> is less than 1 or greater than 200.</exception>
    Task<Route[]> GetRoutesByAthleteIdAsync(long athleteId, int page = 1, int perPage = 30, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Exports a route as a GPX file.
    /// Requires read_all scope for private routes.
    /// </summary>
    /// <param name="id">The identifier of the route.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>The GPX file contents as a string.</returns>
    Task<string> ExportRouteAsGpxAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Exports a route as a GPX file and returns it as a stream.
    /// Requires read_all scope for private routes.
    /// </summary>
    /// <param name="id">The identifier of the route.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>The GPX file contents as a stream.</returns>
    Task<Stream> ExportRouteAsGpxStreamAsync(long id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Exports a route as a TCX file.
    /// Requires read_all scope for private routes.
    /// </summary>
    /// <param name="id">The identifier of the route.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>The TCX file contents as a string.</returns>
    Task<string> ExportRouteAsTcxAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Exports a route as a TCX file and returns it as a stream.
    /// Requires read_all scope for private routes.
    /// </summary>
    /// <param name="id">The identifier of the route.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>The TCX file contents as a stream.</returns>
    Task<Stream> ExportRouteAsTcxStreamAsync(long id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Returns the given route's streams. Requires read_all scope for private routes.
    /// </summary>
    /// <param name="id">The identifier of the route.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>The route's streams (distance, latlng, altitude only).</returns>
    Task<ActivityStreams?> GetRouteStreamsAsync(long id, CancellationToken cancellationToken = default);
}