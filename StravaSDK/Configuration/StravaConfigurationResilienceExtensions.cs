using StravaSDK.Clients;

namespace StravaSDK.Configuration;

/// <summary>
/// Extension methods for configuring resilience options on Strava client configurations.
/// </summary>
public static class StravaConfigurationResilienceExtensions
{
    /// <summary>
    /// Configures the retry policy for Strava API requests.
    /// </summary>
    /// <typeparam name="T">The configuration type.</typeparam>
    /// <param name="configuration">The configuration instance.</param>
    /// <param name="maxRetryAttempts">The maximum number of retry attempts. Defaults to 3.</param>
    /// <param name="baseDelay">The base delay between retries. Defaults to 1 second.</param>
    /// <param name="maxDelay">The maximum delay between retries. Defaults to 30 seconds.</param>
    /// <param name="useJitter">Whether to add random jitter to retry delays. Defaults to true.</param>
    /// <returns>The configuration instance for method chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="configuration"/> is <c>null</c>.</exception>
    public static T WithRetryPolicy<T>(
        this T configuration,
        int maxRetryAttempts = 3,
        TimeSpan? baseDelay = null,
        TimeSpan? maxDelay = null,
        bool useJitter = true)
        where T : IStravaConfiguration
    {
        ArgumentNullException.ThrowIfNull(configuration);

        configuration.ResilienceOptions.MaxRetryAttempts = maxRetryAttempts;
        configuration.ResilienceOptions.BaseDelay = baseDelay ?? TimeSpan.FromSeconds(1);
        configuration.ResilienceOptions.MaxDelay = maxDelay ?? TimeSpan.FromSeconds(30);
        configuration.ResilienceOptions.UseJitter = useJitter;

        return configuration;
    }

    /// <summary>
    /// Disables automatic retries for Strava API requests.
    /// </summary>
    /// <typeparam name="T">The configuration type.</typeparam>
    /// <param name="configuration">The configuration instance.</param>
    /// <returns>The configuration instance for method chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="configuration"/> is <c>null</c>.</exception>
    public static T DisableRetries<T>(this T configuration)
        where T : IStravaConfiguration
    {
        ArgumentNullException.ThrowIfNull(configuration);

        configuration.ResilienceOptions.MaxRetryAttempts = 0;
        return configuration;
    }
}
