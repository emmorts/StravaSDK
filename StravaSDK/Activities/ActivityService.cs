using System.Globalization;
using System.Runtime.CompilerServices;
using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;
using StravaSDK.Clients;
using StravaSDK.Common;
using StravaSDK.Extensions;

namespace StravaSDK.Activities;

/// <summary>
/// Default <see cref="IActivityService"/> implementation backed by the Strava v3 activities endpoints.
/// </summary>
/// <param name="httpClient">The HTTP client for making requests to the Strava API.</param>
public sealed class ActivityService(IStravaHttpClient httpClient) : IActivityService
{
    private readonly IStravaHttpClient _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

    /// <inheritdoc />
    public async Task<IReadOnlyList<SummaryActivity>> ListAsync(
        DateTimeOffset? before = null,
        DateTimeOffset? after = null,
        int page = 1,
        int perPage = 30,
        CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidatePaginationParameters(page, perPage);

        var url = $"athlete/activities?page={page}&per_page={perPage}";

        if (before.HasValue)
        {
            url += $"&before={before.Value.ToUnixTimeSeconds()}";
        }
        if (after.HasValue)
        {
            url += $"&after={after.Value.ToUnixTimeSeconds()}";
        }

        return await _httpClient.GetAsync<List<SummaryActivity>>(url, cancellationToken).ConfigureAwait(false) ?? [];
    }

    /// <inheritdoc />
    public async IAsyncEnumerable<SummaryActivity> ListAllAsync(
        DateTimeOffset? before = null,
        DateTimeOffset? after = null,
        int perPage = 30,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidatePaginationParameters(1, perPage);

        var page = 1;

        while (true)
        {
            var activities = await ListAsync(before, after, page, perPage, cancellationToken).ConfigureAwait(false);

            if (activities.Count == 0)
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

    /// <inheritdoc />
    public async Task<DetailedActivity> GetAsync(
        long id,
        bool? includeAllEfforts = null,
        CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));

        var url = $"activities/{id}";

        if (includeAllEfforts.HasValue)
        {
            url += $"?include_all_efforts={includeAllEfforts}";
        }

        var activity = await _httpClient.GetAsync<DetailedActivity>(url, cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(activity, nameof(GetAsync));
    }

    /// <inheritdoc />
    public async Task<ActivityStreams> GetStreamsAsync(
        long id,
        IEnumerable<StreamType> keys,
        CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        var validatedKeys = StreamHelper.ValidateAndCreateStreamRequest(keys, "activity");
        var keyString = string.Join(",", validatedKeys.Select(x => x.ToQueryString()));
        var url = $"activities/{id}/streams?keys={keyString}&key_by_type=true";

        var streams = await _httpClient.GetAsync<ActivityStreams>(url, cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(streams, nameof(GetStreamsAsync));
    }

    /// <inheritdoc />
    public Task<ActivityStreams> GetStreamsAsync(long id, CancellationToken cancellationToken = default) =>
        GetStreamsAsync(id, StreamHelper.GetCommonActivityStreamTypes(), cancellationToken);

    /// <inheritdoc />
    public async Task<DetailedActivity> CreateAsync(
        CreateActivityRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        using var content = new FormUrlEncodedContent(BuildCreateActivityForm(request));
        var created = await _httpClient.PostAsync<DetailedActivity>("activities", content, cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(created, nameof(CreateAsync));
    }

    private static IEnumerable<KeyValuePair<string, string>> BuildCreateActivityForm(CreateActivityRequest request)
    {
        yield return new("name", request.Name);
        yield return new("sport_type", request.SportType);
        yield return new("start_date_local", request.StartDateLocal.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture));
        yield return new("elapsed_time", request.ElapsedTime.ToString(CultureInfo.InvariantCulture));

        if (!string.IsNullOrEmpty(request.Type))
            yield return new("type", request.Type);
        if (request.Description is not null)
            yield return new("description", request.Description);
        if (request.Distance.HasValue)
            yield return new("distance", request.Distance.Value.ToString(CultureInfo.InvariantCulture));
        if (request.Trainer.HasValue)
            yield return new("trainer", request.Trainer.Value.ToString(CultureInfo.InvariantCulture));
        if (request.Commute.HasValue)
            yield return new("commute", request.Commute.Value.ToString(CultureInfo.InvariantCulture));
        if (!string.IsNullOrEmpty(request.Visibility))
            yield return new("visibility", request.Visibility);

        if (request.Tags is not null)
        {
            foreach (var tag in request.Tags.EnumerateSet())
                yield return new($"tags[{tag.Key}]", tag.Value ? "true" : "false");
        }
    }

    /// <inheritdoc />
    public async Task<DetailedActivity> UpdateAsync(
        long id,
        UpdatableActivity request,
        CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        ArgumentNullException.ThrowIfNull(request);
        var updated = await _httpClient.PutAsync<UpdatableActivity, DetailedActivity>($"activities/{id}", request, cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(updated, nameof(UpdateAsync));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Lap>> GetLapsAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        return await _httpClient.GetAsync<List<Lap>>($"activities/{id}/laps", cancellationToken).ConfigureAwait(false) ?? [];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<ActivityZone>> GetZonesAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        return await _httpClient.GetAsync<List<ActivityZone>>($"activities/{id}/zones", cancellationToken).ConfigureAwait(false) ?? [];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Comment>> GetCommentsAsync(
        long id,
        int? page = null,
        int? perPage = null,
        int? pageSize = null,
        string? afterCursor = null,
        CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));

        if (page.HasValue && perPage.HasValue)
        {
            ValidationHelper.ValidatePaginationParameters(page.Value, perPage.Value);
        }
        else if (page.HasValue)
        {
            ValidationHelper.ValidateGreaterThanZero(page.Value, nameof(page));
        }
        else if (perPage.HasValue)
        {
            ValidationHelper.ValidateGreaterThanZero(perPage.Value, nameof(perPage));
        }

        if (pageSize.HasValue)
        {
            ValidationHelper.ValidateGreaterThanZero(pageSize.Value, nameof(pageSize));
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
            queryParams.Add($"after_cursor={Uri.EscapeDataString(afterCursor)}");
        }

        if (queryParams.Count > 0)
        {
            url += "?" + string.Join("&", queryParams);
        }

        return await _httpClient.GetAsync<List<Comment>>(url, cancellationToken).ConfigureAwait(false) ?? [];
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SummaryAthlete>> GetKudoersAsync(
        long id,
        int page = 1,
        int perPage = 30,
        CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        ValidationHelper.ValidatePaginationParameters(page, perPage);
        return await _httpClient.GetAsync<List<SummaryAthlete>>($"activities/{id}/kudos?page={page}&per_page={perPage}", cancellationToken).ConfigureAwait(false) ?? [];
    }
}
