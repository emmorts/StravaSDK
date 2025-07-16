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
public sealed class SegmentService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : StravaService<SegmentService>(configuration, stravaHttpClient), ISegmentService
{
    /// <summary>
    /// Returns a segment using its identifier. Requires read_all scope for private segments.
    /// </summary>
    /// <param name="id">The identifier of the segment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detailed segment.</returns>
    public Task<DetailedSegment?> GetSegmentAsync(long id, CancellationToken cancellationToken = default)
    {
        ValidationHelper.ValidateGreaterThanZero(id, nameof(id));
        return HttpClient.GetAsync<DetailedSegment>($"segments/{id}", cancellationToken);
    }

    /// <summary>
    /// Returns the given segment's streams. Requires read_all scope for private segments.
    /// </summary>
    /// <param name="id">The identifier of the segment.</param>
    /// <param name="keys">The types of streams to return. For segments, only distance, latlng, and altitude are supported.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested streams.</returns>
    public Task<ActivityStreams?> GetSegmentStreamsAsync(long id, IEnumerable<StreamType> keys, CancellationToken cancellationToken = default)
    {
        // Validate stream types for segments
        if (!StreamTypeExtensions.ValidateStreamTypes(keys, "segment"))
        {
            var supportedTypes = StreamTypeExtensions.GetSegmentStreamTypes();
            throw new ArgumentException($"Invalid stream types for segments. Supported types: {string.Join(", ", supportedTypes)}", nameof(keys));
        }

        var keyString = string.Join(",", keys.Select(x => x.ToQueryString()));
        var url = $"segments/{id}/streams?keys={keyString}&key_by_type=true";

        return HttpClient.GetAsync<ActivityStreams>(url, cancellationToken);
    }

    /// <summary>
    /// Returns the top 10 segments matching a given criteria. Requires read_all scope.
    /// </summary>
    /// <param name="bounds">The latitude and longitude for two points describing a rectangular boundary for the search: [southwest corner latitude, southwest corner longitude, northeast corner latitude, northeast corner longitude].</param>
    /// <param name="activityType">Desired activity type. May be "running" or "riding".</param>
    /// <param name="minCat">The minimum climb category. 0 = uncategorized, 1 = Category 4, 2 = Category 3, 3 = Category 2, 4 = Category 1, 5 = Hors Catégorie.</param>
    /// <param name="maxCat">The maximum climb category. 0 = uncategorized, 1 = Category 4, 2 = Category 3, 3 = Category 2, 4 = Category 1, 5 = Hors Catégorie.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The segments matching the criteria.</returns>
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

    /// <summary>
    /// Returns a list of the segments starred by the authenticated athlete. Requires read_all scope.
    /// </summary>
    /// <param name="page">The page number to return.</param>
    /// <param name="perPage">The number of items per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The starred segments.</returns>
    public async Task<IList<StarredSegment>?> GetStarredSegmentsAsync(int page = 1, int perPage = 30, CancellationToken cancellationToken = default)
    {
        var url = $"segments/starred?page={page}&per_page={perPage}";
        var result = await HttpClient.GetAsync<List<StarredSegment>>(url, cancellationToken);
        return result;
    }

    /// <summary>
    /// Stars or unstars a segment. Requires profile:write scope.
    /// </summary>
    /// <param name="id">The identifier of the segment.</param>
    /// <param name="starred">Whether to star the segment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response indicating the current starred state.</returns>
    public Task<StarSegmentResponse?> StarSegmentAsync(long id, bool starred, CancellationToken cancellationToken = default)
    {
        var request = new StarSegmentRequest { Starred = starred };
        return HttpClient.PutAsync<StarSegmentRequest, StarSegmentResponse>($"segments/{id}/starred", request, cancellationToken);
    }
}