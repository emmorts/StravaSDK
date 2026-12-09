using StravaSDK.Activities.Models;
using StravaSDK.Common;
using StravaSDK.Segments.Models;

namespace StravaSDK.Segments;

/// <summary>
/// Service for managing segments.
/// </summary>
public interface ISegmentService
{
    /// <summary>
    /// Returns a segment using its identifier. Requires the <c>read_all</c> scope for private segments.
    /// </summary>
    /// <param name="id">The identifier of the segment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detailed segment representation.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    Task<DetailedSegment> GetAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the given segment's streams. Requires the <c>read_all</c> scope for private segments.
    /// </summary>
    /// <param name="id">The identifier of the segment.</param>
    /// <param name="keys">The stream types to return. For segments, only <see cref="StreamType.Distance"/>, <see cref="StreamType.Latlng"/>, and <see cref="StreamType.Altitude"/> are supported.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested streams keyed by stream type.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="keys"/> contains no usable stream type or a stream type that is not supported for segments.</exception>
    Task<ActivityStreams> GetStreamsAsync(long id, IEnumerable<StreamType> keys, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the top 10 segments matching the given criteria. Requires the <c>read_all</c> scope.
    /// </summary>
    /// <param name="request">The segment exploration bounds and filter criteria.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The segments matching the criteria.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="request"/> or its coordinates are <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when <see cref="ExploreSegmentsRequest.ActivityType"/> is neither <c>running</c> nor <c>riding</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when coordinates or climb categories are outside the valid range.</exception>
    Task<ExploreSegmentsResponse> ExploreAsync(ExploreSegmentsRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the top 10 segments within the specified bounding box. Requires the <c>read_all</c> scope.
    /// </summary>
    /// <param name="southWest">The southwest corner of the search area.</param>
    /// <param name="northEast">The northeast corner of the search area.</param>
    /// <param name="activityType">The desired activity type, either <c>running</c> or <c>riding</c>. When <see langword="null"/> or empty, results for all activity types are returned.</param>
    /// <param name="minCat">The minimum climb category to include, from 0 to 5. 0 = uncategorized, 1 = Category 4, 2 = Category 3, 3 = Category 2, 4 = Category 1, 5 = Hors Catégorie.</param>
    /// <param name="maxCat">The maximum climb category to include, from 0 to 5. 0 = uncategorized, 1 = Category 4, 2 = Category 3, 3 = Category 2, 4 = Category 1, 5 = Hors Catégorie.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The segments matching the criteria.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="southWest"/> or <paramref name="northEast"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="activityType"/> is neither <c>running</c> nor <c>riding</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when coordinates or climb categories are outside the valid range.</exception>
    Task<ExploreSegmentsResponse> ExploreAsync(
        Coordinates southWest,
        Coordinates northEast,
        string? activityType = null,
        int? minCat = null,
        int? maxCat = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a paginated list of the segments starred by the authenticated athlete. Requires the <c>read_all</c> scope.
    /// </summary>
    /// <param name="page">The page number to return, starting at 1.</param>
    /// <param name="perPage">The number of segments per page. Defaults to 30.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The starred segments, or an empty list when none are returned.</returns>
    Task<IReadOnlyList<SummarySegment>> ListStarredAsync(int page = 1, int perPage = 30, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stars or unstars a segment. Requires the <c>profile:write</c> scope.
    /// </summary>
    /// <param name="id">The identifier of the segment.</param>
    /// <param name="starred">Whether to star the segment (<see langword="true"/>) or unstar it (<see langword="false"/>).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response indicating the segment's current starred state.</returns>
    Task<StarSegmentResponse> StarAsync(long id, bool starred, CancellationToken cancellationToken = default);
}
