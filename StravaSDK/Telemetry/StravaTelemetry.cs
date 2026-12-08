using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace StravaSDK.Telemetry;

/// <summary>
/// OpenTelemetry-compatible instrumentation for the Strava SDK.
/// </summary>
internal static class StravaTelemetry
{
    /// <summary>
    /// The name of the <see cref="System.Diagnostics.ActivitySource"/> created by the SDK.
    /// </summary>
    public const string ActivitySourceName = "StravaSDK";

    /// <summary>
    /// The activity source that emits client spans for Strava HTTP requests.
    /// </summary>
    public static readonly ActivitySource ActivitySource = new(ActivitySourceName, "1.0.0");

    /// <summary>
    /// The meter that provides the SDK's counters.
    /// </summary>
    public static readonly Meter Meter = new("StravaSDK", "1.0.0");

    /// <summary>
    /// Counts retried Strava HTTP requests.
    /// </summary>
    public static readonly Counter<long> HttpRetries = Meter.CreateCounter<long>(
        "strava.http.retries",
        description: "Total Strava HTTP request retries");

    /// <summary>
    /// Counts Strava HTTP requests that received a response.
    /// </summary>
    public static readonly Counter<long> HttpRequests = Meter.CreateCounter<long>(
        "strava.http.requests",
        description: "Total Strava HTTP requests");

    /// <summary>
    /// Counts Strava HTTP responses with an unsuccessful status code.
    /// </summary>
    public static readonly Counter<long> HttpErrors = Meter.CreateCounter<long>(
        "strava.http.errors",
        description: "Total Strava HTTP error responses");

    /// <summary>
    /// Counts rate-limit events, whether the client-side limiter or Strava rejected the request.
    /// </summary>
    public static readonly Counter<long> RateLimitExceeded = Meter.CreateCounter<long>(
        "strava.rate_limit.exceeded",
        description: "Total rate limit events");

    /// <summary>
    /// Counts access-token refresh attempts.
    /// </summary>
    public static readonly Counter<long> TokenRefresh = Meter.CreateCounter<long>(
        "strava.token.refresh",
        description: "Total token refresh attempts");
}
