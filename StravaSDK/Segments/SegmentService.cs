using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Common;
using StravaSDK.Configuration;
using StravaSDK.Extensions;
using StravaSDK.Segments.Models;

namespace StravaSDK.Segments;

/// <summary>
/// Service for managing segments.
/// </summary>
/// <param name="configuration">The Strava client configuration.</param>
/// <param name="stravaHttpClient">The HTTP client for making requests to the Strava API.</param>
public sealed class SegmentService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : StravaService<SegmentService>(configuration, stravaHttpClient), ISegmentService
{
    /// <inheritdoc />
    public Task<DetailedSegment?> GetSegmentAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        return HttpClient.GetAsync<DetailedSegment>($"segments/{id}", cancellationToken);
    }

    /// <inheritdoc />
    public Task<ActivityStreams?> GetSegmentStreamsAsync(long id, IEnumerable<StreamType> keys, CancellationToken cancellationToken = default)
    {
        var validatedKeys = StreamHelper.ValidateAndCreateStreamRequest(keys, "segment");
        var keyString = string.Join(",", validatedKeys.Select(x => x.ToQueryString()));
        var url = $"segments/{id}/streams?keys={keyString}&key_by_type=true";

        return HttpClient.GetAsync<ActivityStreams>(url, cancellationToken);
    }

    /// <inheritdoc />
    public Task<ExploreSegmentsResponse?> ExploreSegmentsAsync(string bounds, string? activityType = null, int? minCat = null, int? maxCat = null, CancellationToken cancellationToken = default)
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
        
        if (!string.IsNullOrEmpty(activityType))
        {
            if (activityType != "running" && activityType != "riding")
            {
                throw new ArgumentException("Activity type must be 'running' or 'riding'.", nameof(activityType));
            }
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

        return HttpClient.GetAsync<ExploreSegmentsResponse>(url, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IList<SummarySegment>?> GetStarredSegmentsAsync(int page = 1, int perPage = 30, CancellationToken cancellationToken = default)
    {
        var url = $"segments/starred?page={page}&per_page={perPage}";
        var result = await HttpClient.GetAsync<List<SummarySegment>>(url, cancellationToken);
        return result;
    }

    /// <inheritdoc />
    public async Task<StarSegmentResponse?> StarSegmentAsync(long id, bool starred, CancellationToken cancellationToken = default)
    {
        using var content = new FormUrlEncodedContent(
            [new KeyValuePair<string, string>("starred", starred ? "true" : "false")]);
        return await HttpClient.PutAsync<StarSegmentResponse>($"segments/{id}/starred", content, cancellationToken);
    }
}
