using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;

namespace StravaSDK.Activities;

/// <summary>
/// Provides access to Strava activity operations, including listing, creating and updating activities,
/// and retrieving an activity's streams, laps, zones, comments and kudos.
/// </summary>
public interface IActivityService : IStravaService<ActivityService>
{
    /// <summary>
    /// Returns a list of the authenticated athlete's activities in reverse chronological order.
    /// </summary>
    /// <param name="before">An epoch timestamp in seconds (UTC) used to filter activities that took place before a certain time.</param>
    /// <param name="after">An epoch timestamp in seconds (UTC) used to filter activities that took place after a certain time.</param>
    /// <param name="page">The page number to return, starting at 1.</param>
    /// <param name="perPage">The number of activities per page, between 1 and 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activities on the requested page, or <see langword="null"/> when the response contains no data.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="page"/> or <paramref name="perPage"/> is outside the allowed range.</exception>
    Task<IList<SummaryActivity>?> ListActivitiesAsync(long? before = null, long? after = null, int page = 1, int perPage = 30, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all the authenticated athlete's activities as an async enumerable, paging through the results
    /// until a page contains fewer than <paramref name="perPage"/> activities.
    /// </summary>
    /// <param name="before">An epoch timestamp in seconds (UTC) used to filter activities that took place before a certain time.</param>
    /// <param name="after">An epoch timestamp in seconds (UTC) used to filter activities that took place after a certain time.</param>
    /// <param name="perPage">The number of activities requested per page, between 1 and 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An async enumerable of activities.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="perPage"/> is outside the allowed range.</exception>
    IAsyncEnumerable<SummaryActivity> GetAllActivitiesAsync(long? before = null, long? after = null, int perPage = 30, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the given activity that is owned by the authenticated athlete. Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="includeAllEfforts">Whether to include all segment efforts. When <see langword="null"/>, the Strava default is used.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's detailed representation, or <see langword="null"/> when it is not found.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    Task<DetailedActivity?> GetActivityAsync(long id, bool? includeAllEfforts, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the given activity's streams. Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="keys">The types of streams to return. <see cref="StreamType.Unknown"/> values are ignored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's requested streams, or <see langword="null"/> when no streams are returned.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    /// <exception cref="ArgumentException">Thrown when no usable stream types are supplied or a stream type is not supported for activities.</exception>
    Task<ActivityStreams?> GetActivityStreamAsync(long id, IEnumerable<StreamType> keys, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the given activity's common streams (time, distance, latlng, altitude, heartrate, watts). Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's common streams, or <see langword="null"/> when no streams are returned.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    Task<ActivityStreams?> GetActivityStreamAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a manual activity for an athlete, requires activity:write scope.
    /// </summary>
    /// <param name="createActivityRequest">The activity to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's detailed representation, or <see langword="null"/> when the response contains no data.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="createActivityRequest"/> is <see langword="null"/>.</exception>
    Task<DetailedActivity?> CreateActivityAsync(CreateActivityRequest createActivityRequest, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the given activity that is owned by the authenticated athlete. Requires activity:write. Also requires activity:read_all in order to update Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="updatableActivity">The activity updates. Only populated properties are sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's detailed representation, or <see langword="null"/> when the response contains no data.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="updatableActivity"/> is <see langword="null"/>.</exception>
    Task<DetailedActivity?> UpdateActivityAsync(long id, UpdatableActivity updatableActivity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the laps of an activity identified by an identifier. Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's laps, or <see langword="null"/> when the response contains no data.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    Task<IList<Lap>?> GetActivityLapsAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Summit Feature. Returns the zones of a given activity. Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's zones, or <see langword="null"/> when the response contains no data.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    Task<IList<ActivityZone>?> GetActivityZonesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the comments on the given activity. Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="page">The page number to return. Deprecated; prefer <paramref name="afterCursor"/>.</param>
    /// <param name="perPage">The number of items per page. Deprecated; prefer <paramref name="pageSize"/>.</param>
    /// <param name="pageSize">The number of items per page. Defaults to 30.</param>
    /// <param name="afterCursor">Cursor of the last item in the previous page of results, used to request the subsequent page of results.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's comments, or <see langword="null"/> when the response contains no data.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/>, <paramref name="page"/>, <paramref name="perPage"/> or <paramref name="pageSize"/> is not greater than zero, or when the pagination parameters are outside the allowed range.</exception>
    Task<IList<Comment>?> GetActivityCommentsAsync(long id, int? page = null, int? perPage = null, int? pageSize = null, string? afterCursor = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the athletes who kudoed an activity identified by an identifier. Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="page">The page number to return, starting at 1.</param>
    /// <param name="perPage">The number of athletes per page, between 1 and 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The athletes who kudoed the activity, or <see langword="null"/> when the response contains no data.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero or the pagination parameters are outside the allowed range.</exception>
    Task<IList<SummaryAthlete>?> GetActivityKudoersAsync(long id, int page = 1, int perPage = 30, CancellationToken cancellationToken = default);
}
