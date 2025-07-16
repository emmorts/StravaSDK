using System.Runtime.CompilerServices;
using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;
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
        var url = $"athlete/activities?page={page}&per_page={perPage}";
        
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

    public async IAsyncEnumerable<SummaryActivity> GetAllActivitiesAsync(long? before = null, long? after = null, int perPage = 30, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var page = 1;
        
        while (true)
        {
            var activities = await ListActivitiesAsync(before, after, page, perPage, cancellationToken);
            
            if (activities == null || activities.Count == 0)
                break;
            
            foreach (var activity in activities)
            {
                yield return activity;
            }
            
            // If we got fewer results than requested, we've reached the end
            if (activities.Count < perPage)
                break;
            
            page++;
        }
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
        // Validate that at least one stream type is requested
        if (!keys.Any())
        {
            throw new ArgumentException("At least one stream type must be specified", nameof(keys));
        }

        var keyString = string.Join(",", keys.Select(x => x.ToQueryString()));
        var url = $"activities/{id}/streams?keys={keyString}&key_by_type=true";

        return HttpClient.GetAsync<ActivityStreams>(url, cancellationToken);
    }

    public Task<ActivityStreams?> GetActivityStreamAsync(long id, CancellationToken cancellationToken = default)
    {
        var commonKeys = StreamHelper.GetCommonActivityStreamTypes();
        return GetActivityStreamAsync(id, commonKeys, cancellationToken);
    }

    public Task<DetailedActivity?> CreateActivityAsync(CreateActivityRequest createActivityRequest, CancellationToken cancellationToken = default)
    {
        return HttpClient.PostAsync<CreateActivityRequest, DetailedActivity>("activities", createActivityRequest, cancellationToken);
    }

    public Task<DetailedActivity?> UpdateActivityAsync(long id, UpdatableActivity updatableActivity, CancellationToken cancellationToken = default)
    {
        return HttpClient.PutAsync<UpdatableActivity, DetailedActivity>($"activities/{id}", updatableActivity, cancellationToken);
    }

    public async Task<IList<Lap>?> GetActivityLapsAsync(long id, CancellationToken cancellationToken = default)
    {
        var result = await HttpClient.GetAsync<List<Lap>>($"activities/{id}/laps", cancellationToken);
        return result;
    }

    public async Task<IList<ActivityZone>?> GetActivityZonesAsync(long id, CancellationToken cancellationToken = default)
    {
        var result = await HttpClient.GetAsync<List<ActivityZone>>($"activities/{id}/zones", cancellationToken);
        return result;
    }

    public async Task<IList<Comment>?> GetActivityCommentsAsync(long id, int? page = null, int? perPage = null, int? pageSize = null, string? afterCursor = null, CancellationToken cancellationToken = default)
    {
        var url = $"activities/{id}/comments";
        var queryParams = new List<string>();

        if (page.HasValue)
        {
            queryParams.Add($"page={page}");
        }
        if (perPage.HasValue)
        {
            queryParams.Add($"per_page={perPage}");
        }
        if (pageSize.HasValue)
        {
            queryParams.Add($"page_size={pageSize}");
        }
        if (!string.IsNullOrEmpty(afterCursor))
        {
            queryParams.Add($"after_cursor={afterCursor}");
        }

        if (queryParams.Count > 0)
        {
            url += "?" + string.Join("&", queryParams);
        }

        var result = await HttpClient.GetAsync<List<Comment>>(url, cancellationToken);
        return result;
    }

    public async Task<IList<SummaryAthlete>?> GetActivityKudoersAsync(long id, int page = 1, int perPage = 30, CancellationToken cancellationToken = default)
    {
        var url = $"activities/{id}/kudos?page={page}&per_page={perPage}";
        var result = await HttpClient.GetAsync<List<SummaryAthlete>>(url, cancellationToken);
        return result;
    }
}