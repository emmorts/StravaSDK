using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Common;
using StravaSDK.Extensions;
using StravaSDK.Segments.Models;

namespace StravaSDK.Segments;

/// <summary>
/// Service for managing segment efforts.
/// </summary>
/// <param name="httpClient">The HTTP client for making requests to the Strava API.</param>
public sealed class SegmentEffortService(IStravaHttpClient httpClient) : ISegmentEffortService
{
    private readonly IStravaHttpClient _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));

    /// <inheritdoc />
    public async Task<IReadOnlyList<DetailedSegmentEffort>> ListAsync(
        long segmentId,
        DateTime? startDateLocal = null,
        DateTime? endDateLocal = null,
        int perPage = 30,
        CancellationToken cancellationToken = default)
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

        return await _httpClient.GetAsync<List<DetailedSegmentEffort>>(url, cancellationToken).ConfigureAwait(false) ?? [];
    }

    /// <inheritdoc />
    public async Task<DetailedSegmentEffort> GetAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        var effort = await _httpClient.GetAsync<DetailedSegmentEffort>($"segment_efforts/{id}", cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(effort, nameof(GetAsync));
    }

    /// <inheritdoc />
    public async Task<ActivityStreams> GetStreamsAsync(
        long id,
        IEnumerable<StreamType> keys,
        CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        var validatedKeys = StreamHelper.ValidateAndCreateStreamRequest(keys, "segment_effort");
        var keyString = string.Join(",", validatedKeys.Select(x => x.ToQueryString()));
        var url = $"segment_efforts/{id}/streams?keys={keyString}&key_by_type=true";

        var streams = await _httpClient.GetAsync<ActivityStreams>(url, cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(streams, nameof(GetStreamsAsync));
    }
}
