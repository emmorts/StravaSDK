using StravaSDK.Activities.Models;
using StravaSDK.Segments.Models;

namespace StravaSDK.Segments;

/// <summary>
/// Service for managing segment efforts.
/// </summary>
public interface ISegmentEffortService : IStravaService<SegmentEffortService>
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
    Task<IList<DetailedSegmentEffort>?> ListSegmentEffortsAsync(long segmentId, DateTime? startDateLocal = null, DateTime? endDateLocal = null, int perPage = 30, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a segment effort from an activity that is owned by the authenticated athlete. Requires subscription.
    /// </summary>
    /// <param name="id">The identifier of the segment effort.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A segment effort.</returns>
    Task<DetailedSegmentEffort?> GetSegmentEffortAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a set of streams for a segment effort completed by the authenticated athlete. Requires read_all scope.
    /// </summary>
    /// <param name="id">The identifier of the segment effort.</param>
    /// <param name="keys">The types of streams to return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested streams.</returns>
    Task<ActivityStreams?> GetSegmentEffortStreamsAsync(long id, IEnumerable<StreamType> keys, CancellationToken cancellationToken = default);
}