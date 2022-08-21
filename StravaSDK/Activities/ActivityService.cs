using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK.Activities;

public sealed class ActivityService : StravaService<ActivityService>, IActivityService
{
    public ActivityService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient) 
        : base(configuration, stravaHttpClient)
    {
    }

    public async Task<IList<SummaryActivity>?> ListActivitiesAsync(long? before = null, long? after = null, int page = 1, 
        int perPage = 30, CancellationToken cancellationToken = default)
    {
        var url = $"activities?page={page}&per_page={perPage}";
        
        if (before.HasValue)
        {
            url += $"&before={before}";
        }
        if (after.HasValue)
        {
            url += $"&after={after}";
        }

        return await HttpClient.GetAsync<List<SummaryActivity>>(url, cancellationToken);
    }

    public Task<DetailedActivity?> GetActivityAsync(long id, bool? includeAllEfforts, CancellationToken cancellationToken = default)
    {
        var url = $"activities/{id}";
        
        if (includeAllEfforts.HasValue)
        {
            url += $"?include_all_efforts={includeAllEfforts}";
        }

        return HttpClient.GetAsync<DetailedActivity>(url, cancellationToken);
    }
}