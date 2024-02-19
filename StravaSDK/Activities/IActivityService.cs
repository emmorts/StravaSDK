using StravaSDK.Activities.Models;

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
}