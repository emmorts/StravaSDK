using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.OAuth;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Extension methods for IServiceCollection to register token management services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds token management services to the service collection with in-memory token storage.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddStravaTokenManagement(this IServiceCollection services)
    {
        return services.AddStravaTokenManagement<MemoryTokenStore>();
    }

    /// <summary>
    /// Adds token management services to the service collection with a custom token store.
    /// </summary>
    /// <typeparam name="TTokenStore">The token store implementation type.</typeparam>
    /// <param name="services">The service collection.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddStravaTokenManagement<TTokenStore>(this IServiceCollection services)
        where TTokenStore : class, ITokenStore
    {
        services.TryAddScoped<ITokenStore, TTokenStore>();
        services.TryAddScoped<ITokenManager, TokenManager>();
        
        return services;
    }

    /// <summary>
    /// Adds token management services to the service collection with a custom token store factory.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="tokenStoreFactory">The token store factory.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddStravaTokenManagement(
        this IServiceCollection services,
        Func<IServiceProvider, ITokenStore> tokenStoreFactory)
    {
        ArgumentNullException.ThrowIfNull(tokenStoreFactory);

        services.TryAddScoped(tokenStoreFactory);
        services.TryAddScoped<ITokenManager, TokenManager>();
        
        return services;
    }

    /// <summary>
    /// Adds a managed Strava client to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configureOptions">The configuration action.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddManagedStravaClient(
        this IServiceCollection services,
        Action<ManagedStravaClientConfiguration> configureOptions)
    {
        return services.AddManagedStravaClient((config, _) => configureOptions(config));
    }

    /// <summary>
    /// Adds a managed Strava client to the service collection.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configureOptions">The configuration action with service provider access.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddManagedStravaClient(
        this IServiceCollection services,
        Action<ManagedStravaClientConfiguration, IServiceProvider> configureOptions)
    {
        ArgumentNullException.ThrowIfNull(configureOptions);

        services.AddStravaTokenManagement();

        // Add HTTP client for Strava API calls
        services.AddHttpClient<IStravaHttpClient, StravaHttpClient>((provider, client) =>
        {
            // Configure the HttpClient if needed
        });
        
        services.AddScoped<IStravaHttpClient>(provider =>
        {
            var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
            var httpClient = httpClientFactory.CreateClient(nameof(StravaHttpClient));
            var logger = provider.GetRequiredService<ILogger<StravaHttpClient>>();
            var configuration = provider.GetRequiredService<IStravaConfiguration>();
            var tokenManager = provider.GetRequiredService<ITokenManager>();
            var tokenStore = provider.GetRequiredService<ITokenStore>();
            
            return new StravaHttpClient(httpClient, logger, tokenManager, tokenStore, configuration);
        });

        // Add OAuth service for token refresh operations
        services.AddScoped<IOAuthService, OAuthService>();

        services.AddScoped<StravaClientFactory>();

        services.AddScoped<IStravaConfiguration>(provider =>
        {
            var config = new ManagedStravaClientConfiguration();
            configureOptions(config, provider);
            config.TokenManager = provider.GetRequiredService<ITokenManager>();
            return config;
        });

        services.AddScoped(provider =>
        {
            var clientFactory = provider.GetRequiredService<StravaClientFactory>();
            var tokenManager = provider.GetRequiredService<ITokenManager>();

            return clientFactory.Create<ManagedStravaClientConfiguration>(builder =>
            {
                configureOptions(builder.Build(), provider);
                builder.Build().TokenManager = tokenManager;
            });
        });


        return services;
    }

    /// <summary>
    /// Adds a managed Strava client to the service collection with a custom token store.
    /// </summary>
    /// <typeparam name="TTokenStore">The token store implementation type.</typeparam>
    /// <param name="services">The service collection.</param>
    /// <param name="configureOptions">The configuration action.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddManagedStravaClient<TTokenStore>(
        this IServiceCollection services,
        Action<ManagedStravaClientConfiguration> configureOptions)
        where TTokenStore : class, ITokenStore
    {
        return services.AddManagedStravaClient<TTokenStore>((config, _) => configureOptions(config));
    }

    /// <summary>
    /// Adds a managed Strava client to the service collection with a custom token store.
    /// </summary>
    /// <typeparam name="TTokenStore">The token store implementation type.</typeparam>
    /// <param name="services">The service collection.</param>
    /// <param name="configureOptions">The configuration action with service provider access.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddManagedStravaClient<TTokenStore>(
        this IServiceCollection services,
        Action<ManagedStravaClientConfiguration, IServiceProvider> configureOptions)
        where TTokenStore : class, ITokenStore
    {
        ArgumentNullException.ThrowIfNull(configureOptions);

        services.AddStravaTokenManagement<TTokenStore>();

        // Add HTTP client for Strava API calls
        services.AddHttpClient<IStravaHttpClient, StravaHttpClient>((provider, client) =>
        {
            // Configure the HttpClient if needed
        });
        
        services.AddScoped<IStravaHttpClient>(provider =>
        {
            var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
            var httpClient = httpClientFactory.CreateClient(nameof(StravaHttpClient));
            var logger = provider.GetRequiredService<ILogger<StravaHttpClient>>();
            var configuration = provider.GetRequiredService<IStravaConfiguration>();
            var tokenManager = provider.GetRequiredService<ITokenManager>();
            var tokenStore = provider.GetRequiredService<ITokenStore>();
            
            return new StravaHttpClient(httpClient, logger, tokenManager, tokenStore, configuration);
        });

        // Add OAuth service for token refresh operations
        services.AddScoped<IOAuthService, OAuthService>();

        services.AddScoped<StravaClientFactory>();

        services.AddScoped<IStravaConfiguration>(provider =>
        {
            var config = new ManagedStravaClientConfiguration();
            configureOptions(config, provider);
            config.TokenManager = provider.GetRequiredService<ITokenManager>();
            return config;
        });

        services.AddScoped(provider =>
        {
            var clientFactory = provider.GetRequiredService<StravaClientFactory>();
            var tokenManager = provider.GetRequiredService<ITokenManager>();

            return clientFactory.Create<ManagedStravaClientConfiguration>(builder =>
            {
                configureOptions(builder.Build(), provider);
                builder.Build().TokenManager = tokenManager;
            });
        });


        return services;
    }
}