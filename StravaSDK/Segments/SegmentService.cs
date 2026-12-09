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
        ExploreSegmentsRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.SouthWest);
        ArgumentNullException.ThrowIfNull(request.NorthEast);

        ValidateCoordinates(request.SouthWest, nameof(request.SouthWest));
        ValidateCoordinates(request.NorthEast, nameof(request.NorthEast));

        if (request.MinCat.HasValue)
        {
            ValidationHelper.ValidateRange(request.MinCat.Value, 0, 5, nameof(request.MinCat));
        }

        if (request.MaxCat.HasValue)
        {
            ValidationHelper.ValidateRange(request.MaxCat.Value, 0, 5, nameof(request.MaxCat));
        }

        if (!string.IsNullOrEmpty(request.ActivityType) &&
            request.ActivityType != "running" &&
            request.ActivityType != "riding")
        {
            throw new ArgumentException("Activity type must be 'running' or 'riding'.", nameof(request.ActivityType));
        }

        var bounds = FormattableString.Invariant(
            $"{request.SouthWest.Latitude},{request.SouthWest.Longitude},{request.NorthEast.Latitude},{request.NorthEast.Longitude}");
        var url = $"segments/explore?bounds={bounds}";

        if (!string.IsNullOrEmpty(request.ActivityType))
        {
            url += $"&activity_type={request.ActivityType}";
        }

        if (request.MinCat.HasValue)
        {
            url += $"&min_cat={request.MinCat}";
        }

        if (request.MaxCat.HasValue)
        {
            url += $"&max_cat={request.MaxCat}";
        }

        var response = await _httpClient.GetAsync<ExploreSegmentsResponse>(url, cancellationToken).ConfigureAwait(false);
        return StravaResponseGuard.Require(response, nameof(ExploreAsync));
    }

    /// <inheritdoc />
    public Task<ExploreSegmentsResponse> ExploreAsync(
        Coordinates southWest,
        Coordinates northEast,
        string? activityType = null,
        int? minCat = null,
        int? maxCat = null,
        CancellationToken cancellationToken = default) =>
        ExploreAsync(
            new ExploreSegmentsRequest
            {
                SouthWest = southWest,
                NorthEast = northEast,
                ActivityType = activityType,
                MinCat = minCat,
                MaxCat = maxCat
            },
            cancellationToken);

    private static void ValidateCoordinates(Coordinates coordinates, string paramName)
    {
        if (coordinates.Latitude is < -90m or > 90m)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                coordinates.Latitude,
                "Latitude must be between -90 and 90 degrees.");
        }

        if (coordinates.Longitude is < -180m or > 180m)
        {
            throw new ArgumentOutOfRangeException(
                paramName,
                coordinates.Longitude,
                "Longitude must be between -180 and 180 degrees.");
        }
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
