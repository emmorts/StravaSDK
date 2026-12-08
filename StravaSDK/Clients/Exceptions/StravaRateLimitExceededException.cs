using System.Net;
using StravaSDK.Common;

namespace StravaSDK.Clients.Exceptions;

/// <summary>
/// Exception thrown when a rate limit is exceeded, either client-side or from the Strava API (429).
/// </summary>
public sealed class StravaRateLimitExceededException : StravaHttpException
{
    /// <summary>
    /// Gets a value indicating whether the SDK's local rate limiter rejected the request.
    /// When <c>false</c>, Strava returned HTTP 429.
    /// </summary>
    public bool IsClientSideThrottled { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="StravaRateLimitExceededException"/> class.
    /// </summary>
    /// <param name="fault">The optional parsed error body; normally <c>null</c> for a client-side throttle.</param>
    /// <param name="isClientSideThrottled">Whether the SDK's local rate limiter rejected the request instead of Strava returning 429.</param>
    public StravaRateLimitExceededException(Fault? fault = null, bool isClientSideThrottled = false)
        : base(
            HttpStatusCode.TooManyRequests,
            isClientSideThrottled
                ? "Client-side rate limit exceeded. Please try again later."
                : "Rate limit exceeded. Please try again later.",
            fault)
    {
        IsClientSideThrottled = isClientSideThrottled;
    }
}
