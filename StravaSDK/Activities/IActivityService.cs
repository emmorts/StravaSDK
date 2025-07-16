using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;

namespace StravaSDK.Activities;

public interface IActivityService : IStravaService<ActivityService>
{
    /// <summary>
    /// Returns a list of the authenticated athlete's activities.
    /// </summary>
    /// <param name="before">An epoch timestamp to use for filtering activities that have taken place before a certain time. </param>
    /// <param name="after">An epoch timestamp to use for filtering activities that have taken place after a certain time. </param>
    /// <param name="page">The page number to return.</param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of activities.</returns>
    Task<IList<SummaryActivity>?> ListActivitiesAsync(long? before = null, long? after = null, int page = 1, int perPage = 30, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all the authenticated athlete's activities as an async enumerable.
    /// </summary>
    /// <param name="before">An epoch timestamp to use for filtering activities that have taken place before a certain time. </param>
    /// <param name="after">An epoch timestamp to use for filtering activities that have taken place after a certain time. </param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An async enumerable of activities.</returns>
    IAsyncEnumerable<SummaryActivity> GetAllActivitiesAsync(long? before = null, long? after = null, int perPage = 30, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Returns the given activity that is owned by the authenticated athlete. Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity</param>
    /// <param name="includeAllEfforts">To include all segments efforts.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The activity's detailed representation</returns>
    Task<DetailedActivity?> GetActivityAsync(long id, bool? includeAllEfforts, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the given activity's streams. Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity</param>
    /// <param name="keys">The types of streams to return</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The activity's requested streams</returns>
    Task<ActivityStreams?> GetActivityStreamAsync(long id, IEnumerable<StreamType> keys, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the given activity's common streams (time, distance, latlng, altitude, heartrate, watts). Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The activity's common streams</returns>
    Task<ActivityStreams?> GetActivityStreamAsync(long id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Creates a manual activity for an athlete, requires activity:write scope.
    /// </summary>
    /// <param name="createActivityRequest">The activity to create.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The activity's detailed representation</returns>
    Task<DetailedActivity?> CreateActivityAsync(CreateActivityRequest createActivityRequest, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the given activity that is owned by the authenticated athlete. Requires activity:write. Also requires activity:read_all in order to update Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="updatableActivity">The activity updates.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The activity's detailed representation</returns>
    Task<DetailedActivity?> UpdateActivityAsync(long id, UpdatableActivity updatableActivity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the laps of an activity identified by an identifier. Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Activity Laps.</returns>
    Task<IList<Lap>?> GetActivityLapsAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Summit Feature. Returns the zones of a given activity. Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Activity Zones.</returns>
    Task<IList<ActivityZone>?> GetActivityZonesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the comments on the given activity. Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="page">Deprecated. Prefer to use afterCursor.</param>
    /// <param name="perPage">Deprecated. Prefer to use pageSize.</param>
    /// <param name="pageSize">Number of items per page. Defaults to 30.</param>
    /// <param name="afterCursor">Cursor of the last item in the previous page of results, used to request the subsequent page of results.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Comments.</returns>
    Task<IList<Comment>?> GetActivityCommentsAsync(long id, int? page = null, int? perPage = null, int? pageSize = null, string? afterCursor = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the athletes who kudoed an activity identified by an identifier. Requires activity:read for Everyone and Followers activities. Requires activity:read_all for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="page">The page number to return.</param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Athletes who kudoed the activity.</returns>
    Task<IList<SummaryAthlete>?> GetActivityKudoersAsync(long id, int page = 1, int perPage = 30, CancellationToken cancellationToken = default);
}