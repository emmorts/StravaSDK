namespace StravaSDK;

/// <summary>
/// Options for client-side Strava API rate limiting.
/// </summary>
public sealed class StravaRateLimitOptions
{
    /// <summary>
    /// Gets or sets a value indicating whether client-side rate limiting is enabled.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Gets or sets the maximum number of requests per 15-minute window enforced locally by the client.
    /// Defaults to 100.
    /// </summary>
    public int RequestsPerFifteenMinutes { get; set; } = 100;

    /// <summary>
    /// Gets or sets the maximum number of requests per day enforced locally by the client.
    /// Defaults to 1000.
    /// </summary>
    public int RequestsPerDay { get; set; } = 1000;
}
