using StravaSDK.Activities.Models;
using StravaSDK.Athletes.Models;

namespace StravaSDK.Activities;

/// <summary>
/// Provides access to Strava activity operations, including listing, creating and updating activities,
/// and retrieving an activity's streams, laps, zones, comments and kudos.
/// </summary>
public interface IActivityService
{
    /// <summary>
    /// Returns a page of the authenticated athlete's activities in reverse chronological order.
    /// </summary>
    /// <param name="before">Optional UTC cutoff; returns activities that started before this timestamp.</param>
    /// <param name="after">Optional UTC cutoff; returns activities that started after this timestamp.</param>
    /// <param name="page">The page number to return, starting at 1.</param>
    /// <param name="perPage">The number of activities per page, between 1 and 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activities on the requested page, or an empty list when no activities are returned.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="page"/> or <paramref name="perPage"/> is outside the allowed range.</exception>
    Task<IReadOnlyList<SummaryActivity>> ListAsync(
        DateTimeOffset? before = null,
        DateTimeOffset? after = null,
        int page = 1,
        int perPage = 30,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all matching authenticated athlete activities as an async sequence, paging until a short or empty page is returned.
    /// </summary>
    /// <param name="before">Optional UTC cutoff; returns activities that started before this timestamp.</param>
    /// <param name="after">Optional UTC cutoff; returns activities that started after this timestamp.</param>
    /// <param name="perPage">The number of activities requested per page, between 1 and 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An async enumerable of activities.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="perPage"/> is outside the allowed range.</exception>
    IAsyncEnumerable<SummaryActivity> ListAllAsync(
        DateTimeOffset? before = null,
        DateTimeOffset? after = null,
        int perPage = 30,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the given activity owned by the authenticated athlete.
    /// Requires <c>activity:read</c> for Everyone and Followers activities, or <c>activity:read_all</c> for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="includeAllEfforts">Whether to include all segment efforts. When <see langword="null"/>, the Strava default is used.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's detailed representation.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    Task<DetailedActivity> GetAsync(long id, bool? includeAllEfforts = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the requested time-series streams for an activity.
    /// Requires <c>activity:read</c> for Everyone and Followers activities, or <c>activity:read_all</c> for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="keys">The types of streams to return. <see cref="StreamType.Unknown"/> values are ignored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's requested streams.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    /// <exception cref="ArgumentException">Thrown when no usable stream types are supplied or a stream type is not supported for activities.</exception>
    Task<ActivityStreams> GetStreamsAsync(long id, IEnumerable<StreamType> keys, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the common streams (time, distance, latlng, altitude, heartrate, watts) for an activity.
    /// Requires <c>activity:read</c> for Everyone and Followers activities, or <c>activity:read_all</c> for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's common streams.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    Task<ActivityStreams> GetStreamsAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a manual activity for the authenticated athlete. Requires the <c>activity:write</c> scope.
    /// </summary>
    /// <param name="request">The activity to create.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created activity's detailed representation.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="request"/> is <see langword="null"/>.</exception>
    Task<DetailedActivity> CreateAsync(CreateActivityRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an activity owned by the authenticated athlete.
    /// Requires <c>activity:write</c>, and also <c>activity:read_all</c> for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="request">The activity updates. Only populated properties are sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated activity's detailed representation.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="request"/> is <see langword="null"/>.</exception>
    Task<DetailedActivity> UpdateAsync(long id, UpdatableActivity request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the laps of an activity.
    /// Requires <c>activity:read</c> for Everyone and Followers activities, or <c>activity:read_all</c> for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's laps, or an empty list when none are returned.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    Task<IReadOnlyList<Lap>> GetLapsAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the heart-rate and power zones of an activity (Strava subscriber feature).
    /// Requires <c>activity:read</c> for Everyone and Followers activities, or <c>activity:read_all</c> for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's zones, or an empty list when none are returned.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero.</exception>
    Task<IReadOnlyList<ActivityZone>> GetZonesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the comments on an activity.
    /// Requires <c>activity:read</c> for Everyone and Followers activities, or <c>activity:read_all</c> for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="page">The page number to return. Deprecated; prefer <paramref name="afterCursor"/>.</param>
    /// <param name="perPage">The number of items per page. Deprecated; prefer <paramref name="pageSize"/>.</param>
    /// <param name="pageSize">The number of items per page. Defaults to 30.</param>
    /// <param name="afterCursor">Cursor of the last item in the previous page of results, used to request the subsequent page of results.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity's comments, or an empty list when none are returned.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/>, <paramref name="page"/>, <paramref name="perPage"/> or <paramref name="pageSize"/> is not greater than zero, or when the pagination parameters are outside the allowed range.</exception>
    Task<IReadOnlyList<Comment>> GetCommentsAsync(
        long id,
        int? page = null,
        int? perPage = null,
        int? pageSize = null,
        string? afterCursor = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the athletes who gave kudos to an activity.
    /// Requires <c>activity:read</c> for Everyone and Followers activities, or <c>activity:read_all</c> for Only Me activities.
    /// </summary>
    /// <param name="id">The identifier of the activity.</param>
    /// <param name="page">The page number to return, starting at 1.</param>
    /// <param name="perPage">The number of athletes per page, between 1 and 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The athletes who gave kudos, or an empty list when none are returned.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is not greater than zero or the pagination parameters are outside the allowed range.</exception>
    Task<IReadOnlyList<SummaryAthlete>> GetKudoersAsync(
        long id,
        int page = 1,
        int perPage = 30,
        CancellationToken cancellationToken = default);
}
