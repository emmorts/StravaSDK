using StravaSDK.Activities.Models;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.Extensions;
using StravaSDK.Segments.Models;

namespace StravaSDK.Segments;

/// <summary>
/// Service for managing segment efforts.
/// </summary>
public sealed class SegmentEffortService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : StravaService<SegmentEffortService>(configuration, stravaHttpClient), ISegmentEffortService
{
    /// <summary>
    /// Returns a set of the authenticated athlete's segment efforts for a given segment. Requires subscription.
    /// </summary>
    /// <param name="segmentId">The identifier of the segment.</param>
    /// <param name="startDateLocal">ISO 8601 formatted date time.</param>
    /// <param name="endDateLocal">ISO 8601 formatted date time.</param>
    /// <param name="perPage">Number of items per page. Defaults to 30.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of segment efforts.</returns>
    public async Task<IList<DetailedSegmentEffort>?> ListSegmentEffortsAsync(long segmentId, DateTime? startDateLocal = null, DateTime? endDateLocal = null, int perPage = 30, CancellationToken cancellationToken = default)
    {
        var url = $"segment_efforts?segment_id={segmentId}&per_page={perPage}";
        
        if (startDateLocal.HasValue)
        {
            url += $"&start_date_local={startDateLocal.Value:yyyy-MM-ddTHH:mm:ssZ}";
        }
        
        if (endDateLocal.HasValue)
        {
            url += $"&end_date_local={endDateLocal.Value:yyyy-MM-ddTHH:mm:ssZ}";
        }

        var result = await HttpClient.GetAsync<List<DetailedSegmentEffort>>(url, cancellationToken);
        return result;
    }

    /// <summary>
    /// Returns a segment effort from an activity that is owned by the authenticated athlete. Requires subscription.
    /// </summary>
    /// <param name="id">The identifier of the segment effort.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A segment effort.</returns>
    public Task<DetailedSegmentEffort?> GetSegmentEffortAsync(long id, CancellationToken cancellationToken = default)
    {
        return HttpClient.GetAsync<DetailedSegmentEffort>($"segment_efforts/{id}", cancellationToken);
    }

    /// <summary>
    /// Returns a set of streams for a segment effort completed by the authenticated athlete. Requires read_all scope.
    /// </summary>
    /// <param name="id">The identifier of the segment effort.</param>
    /// <param name="keys">The types of streams to return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested streams.</returns>
    public Task<ActivityStreams?> GetSegmentEffortStreamsAsync(long id, IEnumerable<StreamType> keys, CancellationToken cancellationToken = default)
    {
        // Validate that at least one stream type is requested
        if (!keys.Any())
        {
            throw new ArgumentException("At least one stream type must be specified", nameof(keys));
        }

        var keyString = string.Join(",", keys.Select(x => x.ToQueryString()));
        var url = $"segment_efforts/{id}/streams?keys={keyString}&key_by_type=true";

        return HttpClient.GetAsync<ActivityStreams>(url, cancellationToken);
    }
}