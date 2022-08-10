using StravaSDK.Activities.Models;

namespace StravaSDK.Activities;

public interface IActivityService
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
    Task<IList<SummaryActivity>?> ListActivitiesAsync(int? before = null, int? after = null, int page = 1, int perPage = 30, CancellationToken cancellationToken = default);
}