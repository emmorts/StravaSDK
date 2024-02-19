using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.Extensions;

namespace StravaSDK.Activities;

public sealed class ActivityService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : StravaService<ActivityService>(configuration, stravaHttpClient), IActivityService
{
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
    
    public Task<ActivityStreams?> GetActivityStreamAsync(long id, IEnumerable<StreamType> keys, 
        CancellationToken cancellationToken = default)
    {
        var keyString = string.Join(",", keys.Select(x => x.ToQueryString()));
        var url = $"activities/{id}/streams?keys={keyString}&key_by_type=true";

        return HttpClient.GetAsync<ActivityStreams>(url, cancellationToken);
    }
}