using System.Net;
using StravaSDK.Common;

namespace StravaSDK.Clients.Exceptions;

/// <summary>
/// Exception thrown when a rate limit is exceeded, either client-side or from the Strava API (429).
/// </summary>
public sealed class StravaRateLimitExceededException : StravaHttpException
{
    /// <summary>
    /// True when the SDK's local rate limiter rejected the request; false when Strava returned 429.
    /// </summary>
    public bool IsClientSideThrottled { get; }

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
