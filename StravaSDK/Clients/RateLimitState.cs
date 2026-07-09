using System.Net.Http.Headers;

namespace StravaSDK.Clients;

/// <summary>
/// Represents the current Strava API rate-limit state parsed from response headers.
/// </summary>
/// <param name="FifteenMinuteLimit">The maximum number of requests allowed per 15 minutes.</param>
/// <param name="FifteenMinuteUsage">The number of requests used in the current 15-minute window.</param>
/// <param name="DailyLimit">The maximum number of requests allowed per day.</param>
/// <param name="DailyUsage">The number of requests used today.</param>
public sealed record RateLimitInfo(int FifteenMinuteLimit, int FifteenMinuteUsage, int DailyLimit, int DailyUsage);

/// <summary>
/// Tracks Strava API rate-limit state parsed from <see cref="HttpResponseHeaders"/&gt;.
/// This state is shared across all Strava HTTP clients in the application.
/// </summary>
public sealed class RateLimitState
{
    private const double FifteenMinuteThreshold = 0.8;
    private const double DailyThreshold = 0.9;

    private readonly object _lock = new();
    private RateLimitInfo? _current;

    /// <summary>
    /// Updates the current rate-limit state from the provided HTTP response headers.
    /// Expects <see cref="HttpResponseHeaders"/&gt; containing <strong>X-RateLimit-Limit</strong>
    /// and <strong>X-RateLimit-Usage</strong> headers in the form <code>"15min,daily"</code>.
    /// Malformed or missing headers are ignored.
    /// </summary>
    /// <param name="headers">The HTTP response headers to parse.</param>
    public void UpdateFromHeaders(HttpResponseHeaders headers)
    {
        if (!headers.TryGetValues("X-RateLimit-Limit", out var limitValues) ||
            !headers.TryGetValues("X-RateLimit-Usage", out var usageValues))
        {
            return;
        }

        var limit = ParseHeaderValue(limitValues);
        var usage = ParseHeaderValue(usageValues);

        if (limit is null || usage is null)
        {
            return;
        }

        lock (_lock)
        {
            _current = new RateLimitInfo(limit.Value.FifteenMinute, usage.Value.FifteenMinute, limit.Value.Daily, usage.Value.Daily);
        }
    }

    /// <summary>
    /// Gets a snapshot of the current rate-limit information, or <code>null</code> if no headers have been parsed yet.
    /// </summary>
    /// <returns>The current rate-limit information, or <code>null</code>.</returns>
    public RateLimitInfo? GetCurrentInfo()
    {
        lock (_lock)
        {
            return _current;
        }
    }

    /// <summary>
    /// Gets a value indicating whether the current usage is near the Strava rate limit.
    /// Returns <code>true</code> when 15-minute usage exceeds 80% or daily usage exceeds 90%.
    /// </summary>
    /// <returns><code>true</code> if near the rate limit; otherwise, <code>false</code>.</returns>
    public bool IsNearLimit()
    {
        lock (_lock)
        {
            if (_current is null)
            {
                return false;
            }

            var fifteenMinuteRatio = _current.FifteenMinuteLimit > 0
                ? (double)_current.FifteenMinuteUsage / _current.FifteenMinuteLimit
                : 0;
            var dailyRatio = _current.DailyLimit > 0
                ? (double)_current.DailyUsage / _current.DailyLimit
                : 0;

            return fifteenMinuteRatio >= FifteenMinuteThreshold || dailyRatio >= DailyThreshold;
        }
    }

    private static (int FifteenMinute, int Daily)? ParseHeaderValue(IEnumerable<string> values)
    {
        var value = values.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var parts = value.Split(',');
        if (parts.Length != 2 ||
            !int.TryParse(parts[0].Trim(), out var fifteenMinute) ||
            !int.TryParse(parts[1].Trim(), out var daily))
        {
            return null;
        }

        return (fifteenMinute, daily);
    }
}
