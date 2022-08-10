using StravaSDK.Activities.Models;
using StravaSDK.Clients;

namespace StravaSDK.Activities;

public class ActivityService : IActivityService
{
    private readonly IStravaHttpClient _client;
    
    public ActivityService(IStravaHttpClient stravaHttpClient)
    {
        _client = stravaHttpClient;
    }

    public async Task<IList<SummaryActivity>?> ListActivitiesAsync(int? before = null, int? after = null, int page = 1, 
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

        return await _client.GetAsync<List<SummaryActivity>>(url, cancellationToken);
    }
}