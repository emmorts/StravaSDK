using StravaSDK.Activities.Models;
using StravaSDK.Segments.Models;

namespace StravaSDK.Segments;

/// <summary>
/// Service for managing segment efforts.
/// </summary>
public interface ISegmentEffortService : IStravaService<SegmentEffortService>
{
    /// <summary>
    /// Returns the authenticated athlete's segment efforts for a given segment. Requires a subscription.
    /// </summary>
    /// <param name="segmentId">The identifier of the segment.</param>
    /// <param name="startDateLocal">Only return efforts starting at or after this local date and time. Sent to Strava as an ISO 8601 value with a <c>Z</c> UTC designator.</param>
    /// <param name="endDateLocal">Only return efforts starting at or before this local date and time. Sent to Strava as an ISO 8601 value with a <c>Z</c> UTC designator.</param>
    /// <param name="perPage">The number of efforts per page, from 1 to 200. Defaults to 30.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching segment efforts, or <c>null</c> when Strava returns no content.</returns>
    /// <remarks>The request retrieves only the first page of results; <paramref name="perPage"/> controls that page's size.</remarks>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="segmentId"/> is not greater than zero, or <paramref name="perPage"/> is outside the range 1 to 200.</exception>
    Task<IList<DetailedSegmentEffort>?> ListSegmentEffortsAsync(long segmentId, DateTime? startDateLocal = null, DateTime? endDateLocal = null, int perPage = 30, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a segment effort owned by the authenticated athlete. Requires a subscription.
    /// </summary>
    /// <param name="id">The identifier of the segment effort.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The segment effort, or <c>null</c> when Strava returns no content.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    Task<DetailedSegmentEffort?> GetSegmentEffortAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the streams of a segment effort completed by the authenticated athlete. Requires the <c>read_all</c> scope.
    /// </summary>
    /// <param name="id">The identifier of the segment effort.</param>
    /// <param name="keys">The stream types to return. Any stream type supported for activities may be requested for a segment effort.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested streams keyed by stream type, or <c>null</c> when Strava returns no content.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="keys"/> contains no usable stream type or an unsupported stream type.</exception>
    Task<ActivityStreams?> GetSegmentEffortStreamsAsync(long id, IEnumerable<StreamType> keys, CancellationToken cancellationToken = default);
}
