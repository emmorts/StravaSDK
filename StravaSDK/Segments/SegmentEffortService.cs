using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Common;
using StravaSDK.Configuration;
using StravaSDK.Extensions;
using StravaSDK.Segments.Models;

namespace StravaSDK.Segments;

/// <summary>
/// Service for managing segment efforts.
/// </summary>
/// <param name="configuration">The Strava client configuration.</param>
/// <param name="stravaHttpClient">The HTTP client for making requests to the Strava API.</param>
public sealed class SegmentEffortService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : StravaService<SegmentEffortService>(configuration, stravaHttpClient), ISegmentEffortService
{
    /// <inheritdoc />
    public async Task<IList<DetailedSegmentEffort>?> ListSegmentEffortsAsync(long segmentId, DateTime? startDateLocal = null, DateTime? endDateLocal = null, int perPage = 30, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(segmentId, nameof(segmentId));
        ValidationHelper.ValidatePaginationParameters(1, perPage);

        var url = $"segment_efforts?segment_id={segmentId}&per_page={perPage}";

        if (startDateLocal.HasValue)
        {
            url += $"&start_date_local={startDateLocal.Value:yyyy-MM-ddTHH:mm:ssZ}";
        }

        if (endDateLocal.HasValue)
        {
            url += $"&end_date_local={endDateLocal.Value:yyyy-MM-ddTHH:mm:ssZ}";
        }

        return await HttpClient.GetAsync<List<DetailedSegmentEffort>>(url, cancellationToken);
    }

    /// <inheritdoc />
    public Task<DetailedSegmentEffort?> GetSegmentEffortAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        return HttpClient.GetAsync<DetailedSegmentEffort>($"segment_efforts/{id}", cancellationToken);
    }

    /// <inheritdoc />
    public Task<ActivityStreams?> GetSegmentEffortStreamsAsync(long id, IEnumerable<StreamType> keys, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        var validatedKeys = StreamHelper.ValidateAndCreateStreamRequest(keys, "segment_effort");
        var keyString = string.Join(",", validatedKeys.Select(x => x.ToQueryString()));
        var url = $"segment_efforts/{id}/streams?keys={keyString}&key_by_type=true";

        return HttpClient.GetAsync<ActivityStreams>(url, cancellationToken);
    }
}
