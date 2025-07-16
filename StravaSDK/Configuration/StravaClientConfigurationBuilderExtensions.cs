using StravaSDK.TokenManagement;

namespace StravaSDK.Configuration;

/// <summary>
/// Extension methods for StravaClientConfigurationBuilder to support managed token configuration.
/// </summary>
public static class StravaClientConfigurationBuilderExtensions
{
    /// <summary>
    /// Configures the client to use managed token refresh with the specified token manager.
    /// </summary>
    /// <typeparam name="T">The configuration type.</typeparam>
    /// <param name="builder">The configuration builder.</param>
    /// <param name="tokenManager">The token manager instance.</param>
    /// <returns>The configuration builder for method chaining.</returns>
    public static StravaClientConfigurationBuilder<T> WithManagedToken<T>(
        this StravaClientConfigurationBuilder<T> builder, 
        ITokenManager tokenManager)
        where T : class, IStravaConfiguration, new()
    {
        ArgumentNullException.ThrowIfNull(tokenManager);

        var config = builder.Build();
        if (config is ManagedStravaClientConfiguration managedConfig)
        {
            managedConfig.TokenManager = tokenManager;
        }

        return builder;
    }

    /// <summary>
    /// Configures the client to use managed token refresh.
    /// The token manager will be resolved from the service provider.
    /// </summary>
    /// <typeparam name="T">The configuration type.</typeparam>
    /// <param name="builder">The configuration builder.</param>
    /// <returns>The configuration builder for method chaining.</returns>
    public static StravaClientConfigurationBuilder<T> WithManagedToken<T>(
        this StravaClientConfigurationBuilder<T> builder)
        where T : class, IStravaConfiguration, new()
    {
        // Token manager will be resolved from DI and will use ClientId from configuration
        return builder;
    }
}