using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Common;
using StravaSDK.Extensions;
using StravaSDK.Segments.Models;

namespace StravaSDK.Segments;

/// <summary>
/// Service for managing segments.
/// </summary>
/// <param name="httpClient">The HTTP client for making requests to the Strava API.</param>
public sealed class SegmentService(IStravaHttpClient httpClient) : ISegmentService
{
    private readonly IStravaHttpClient _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

    /// <inheritdoc />
    public async Task<DetailedSegment> GetAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        var segment = await _httpClient.GetAsync<DetailedSegment>($"segments/{id}", cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(segment, nameof(GetAsync));
    }

    /// <inheritdoc />
    public async Task<ActivityStreams> GetStreamsAsync(
        long id,
        IEnumerable<StreamType> keys,
        CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        var validatedKeys = StreamHelper.ValidateAndCreateStreamRequest(keys, "segment");
        var keyString = string.Join(",", validatedKeys.Select(x => x.ToQueryString()));
        var url = $"segments/{id}/streams?keys={keyString}&key_by_type=true";

        var streams = await _httpClient.GetAsync<ActivityStreams>(url, cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(streams, nameof(GetStreamsAsync));
    }

    /// <inheritdoc />
    public async Task<ExploreSegmentsResponse> ExploreAsync(
        string bounds,
        string? activityType = null,
        int? minCat = null,
        int? maxCat = null,
        CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateBoundsFormat(bounds, nameof(bounds));

        if (minCat.HasValue)
        {
            ValidationHelper.ValidateRange(minCat.Value, 0, 5, nameof(minCat));
        }

        if (maxCat.HasValue)
        {
            ValidationHelper.ValidateRange(maxCat.Value, 0, 5, nameof(maxCat));
        }

        if (!string.IsNullOrEmpty(activityType) && activityType != "running" && activityType != "riding")
        {
            throw new ArgumentException("Activity type must be 'running' or 'riding'.", nameof(activityType));
        }

        var url = $"segments/explore?bounds={bounds}";

        if (!string.IsNullOrEmpty(activityType))
        {
            url += $"&activity_type={activityType}";
        }

        if (minCat.HasValue)
        {
            url += $"&min_cat={minCat}";
        }

        if (maxCat.HasValue)
        {
            url += $"&max_cat={maxCat}";
        }

        var response = await _httpClient.GetAsync<ExploreSegmentsResponse>(url, cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(response, nameof(ExploreAsync));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SummarySegment>> ListStarredAsync(
        int page = 1,
        int perPage = 30,
        CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidatePaginationParameters(page, perPage);
        var url = $"segments/starred?page={page}&per_page={perPage}";
        return await _httpClient.GetAsync<List<SummarySegment>>(url, cancellationToken).ConfigureAwait(false) ?? [];
    }

    /// <inheritdoc />
    public async Task<StarSegmentResponse> StarAsync(long id, bool starred, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        using var content = new FormUrlEncodedContent(
            [new KeyValuePair<string, string>("starred", starred ? "true" : "false")]);
        var response = await _httpClient.PutAsync<StarSegmentResponse>($"segments/{id}/starred", content, cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(response, nameof(StarAsync));
    }
}
