using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace StravaSDK.Telemetry;

/// <summary>
/// OpenTelemetry-compatible instrumentation for the Strava SDK.
/// </summary>
internal static class StravaTelemetry
{
    public const string ActivitySourceName = "StravaSDK";

    public static readonly ActivitySource ActivitySource = new(ActivitySourceName, "1.0.0");
    public static readonly Meter Meter = new("StravaSDK", "1.0.0");

    public static readonly Counter<long> HttpRetries = Meter.CreateCounter<long>(
        "strava.http.retries",
        description: "Total Strava HTTP request retries");

    public static readonly Counter<long> HttpRequests = Meter.CreateCounter<long>(
        "strava.http.requests",
        description: "Total Strava HTTP requests");

    public static readonly Counter<long> HttpErrors = Meter.CreateCounter<long>(
        "strava.http.errors",
        description: "Total Strava HTTP error responses");

    public static readonly Counter<long> RateLimitExceeded = Meter.CreateCounter<long>(
        "strava.rate_limit.exceeded",
        description: "Total rate limit events");

    public static readonly Counter<long> TokenRefresh = Meter.CreateCounter<long>(
        "strava.token.refresh",
        description: "Total token refresh attempts");
}
