namespace StravaSDK.Clients;

/// <summary>
/// Options for configuring the Strava SDK's resilience handler, including retry behavior.
/// </summary>
public class StravaResilienceOptions
{
    /// <summary>
    /// Gets or sets the maximum number of retry attempts for transient failures.
    /// Defaults to 3.
    /// </summary>
    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>
    /// Gets or sets the base delay between retry attempts.
    /// Defaults to 1 second.
    /// </summary>
    public TimeSpan BaseDelay { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>
    /// Gets or sets the maximum delay between retry attempts.
    /// Defaults to 30 seconds.
    /// </summary>
    public TimeSpan MaxDelay { get; set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Gets or sets a value indicating whether to add random jitter to retry delays.
    /// Defaults to true.
    /// </summary>
    public bool UseJitter { get; set; } = true;
}
