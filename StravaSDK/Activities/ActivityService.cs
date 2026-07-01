using System.Runtime.CompilerServices;
using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;
using StravaSDK.Clients;
using StravaSDK.Common;
using StravaSDK.Configuration;
using StravaSDK.Extensions;

namespace StravaSDK.Activities;

public sealed class ActivityService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : StravaService<ActivityService>(configuration, stravaHttpClient), IActivityService
{
    public async Task<IList<SummaryActivity>?> ListActivitiesAsync(long? before = null, long? after = null, int page = 1,
        int perPage = 30, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidatePaginationParameters(page, perPage);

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
        ValidationHelper.ValidatePaginationParameters(1, perPage);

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

            if (activities.Count < perPage)
                break;

            page++;
        }
    }

    public Task<DetailedActivity?> GetActivityAsync(long id, bool? includeAllEfforts, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));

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
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        var validatedKeys = StreamHelper.ValidateAndCreateStreamRequest(keys, "activity");
        var keyString = string.Join(",", validatedKeys.Select(x => x.ToQueryString()));
        var url = $"activities/{id}/streams?keys={keyString}&key_by_type=true";

        return HttpClient.GetAsync<ActivityStreams>(url, cancellationToken);
    }

    public Task<ActivityStreams?> GetActivityStreamAsync(long id, CancellationToken cancellationToken = default)
    {
        return GetActivityStreamAsync(id, StreamHelper.GetCommonActivityStreamTypes(), cancellationToken);
    }

    public Task<DetailedActivity?> CreateActivityAsync(CreateActivityRequest createActivityRequest, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(createActivityRequest);
        return HttpClient.PostAsync<CreateActivityRequest, DetailedActivity>("activities", createActivityRequest, cancellationToken);
    }

    public Task<DetailedActivity?> UpdateActivityAsync(long id, UpdatableActivity updatableActivity, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        ArgumentNullException.ThrowIfNull(updatableActivity);
        return HttpClient.PutAsync<UpdatableActivity, DetailedActivity>($"activities/{id}", updatableActivity, cancellationToken);
    }

    public async Task<IList<Lap>?> GetActivityLapsAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        return await HttpClient.GetAsync<List<Lap>>($"activities/{id}/laps", cancellationToken);
    }

    public async Task<IList<ActivityZone>?> GetActivityZonesAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        return await HttpClient.GetAsync<List<ActivityZone>>($"activities/{id}/zones", cancellationToken);
    }

    public async Task<IList<Comment>?> GetActivityCommentsAsync(long id, int? page = null, int? perPage = null, int? pageSize = null, string? afterCursor = null, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));

        if (page.HasValue && perPage.HasValue)
        {
            ValidationHelper.ValidatePaginationParameters(page.Value, perPage.Value);
        }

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

        return await HttpClient.GetAsync<List<Comment>>(url, cancellationToken);
    }

    public async Task<IList<SummaryAthlete>?> GetActivityKudoersAsync(long id, int page = 1, int perPage = 30, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        ValidationHelper.ValidatePaginationParameters(page, perPage);
        return await HttpClient.GetAsync<List<SummaryAthlete>>($"activities/{id}/kudos?page={page}&per_page={perPage}", cancellationToken);
    }
}
