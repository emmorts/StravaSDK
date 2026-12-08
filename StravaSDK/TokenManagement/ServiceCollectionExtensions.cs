using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using StravaSDK;
using StravaSDK.Activities;
using StravaSDK.Athletes;
using StravaSDK.Clients;
using StravaSDK.Clubs;
using StravaSDK.Configuration;
using StravaSDK.Gear;
using StravaSDK.OAuth;
using StravaSDK.Routes;
using StravaSDK.Segments;
using StravaSDK.Subscriptions;
using StravaSDK.Uploads;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Extension methods for registering Strava token management and managed clients with dependency injection.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers token management services using <see cref="MemoryTokenStore"/> as the token store.
    /// </summary>
    /// <param name="services">The service collection to add the services to.</param>
    /// <returns>The same <see cref="IServiceCollection"/> instance for chaining.</returns>
    /// <remarks>
    /// The in-memory store loses all tokens when the application restarts; use the generic overload with
    /// a persistent store for production scenarios.
    /// </remarks>
    public static IServiceCollection AddStravaTokenManagement(this IServiceCollection services)
    {
        return services.AddStravaTokenManagement<MemoryTokenStore>();
    }

    /// <summary>
    /// Registers token management services with the specified token store implementation.
    /// </summary>
    /// <typeparam name="TTokenStore">The <see cref="ITokenStore"/> implementation used to persist tokens.</typeparam>
    /// <param name="services">The service collection to add the services to.</param>
    /// <returns>The same <see cref="IServiceCollection"/> instance for chaining.</returns>
    /// <remarks>
    /// Registers <see cref="TokenRefreshCoordinator"/> and <typeparamref name="TTokenStore"/> as singletons and
    /// <see cref="ITokenManager"/> as scoped, without replacing services that are already registered.
    /// </remarks>
    public static IServiceCollection AddStravaTokenManagement<TTokenStore>(this IServiceCollection services)
        where TTokenStore : class, ITokenStore
    {
        services.TryAddSingleton<TokenRefreshCoordinator>();
        services.TryAddSingleton<ITokenStore, TTokenStore>();
        services.TryAddScoped<ITokenManager, TokenManager>();
        
        return services;
    }

    /// <summary>
    /// Registers a managed Strava client using the configured resilience options without further customization.
    /// </summary>
    /// <param name="services">The service collection to add the services to.</param>
    /// <param name="configureOptions">
    /// A delegate that configures the <see cref="ManagedStravaClientConfiguration"/> using the service provider.
    /// </param>
    /// <returns>The same <see cref="IServiceCollection"/> instance for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="configureOptions"/> is null.</exception>
    public static IServiceCollection AddManagedStravaClient(
        this IServiceCollection services,
        Action<ManagedStravaClientConfiguration, IServiceProvider> configureOptions)
    {
        return services.AddManagedStravaClient(configureOptions, configureResilience: null);
    }

    /// <summary>
    /// Registers a managed Strava client that handles token storage and automatic refresh.
    /// </summary>
    /// <param name="services">The service collection to add the services to.</param>
    /// <param name="configureOptions">
    /// A delegate that configures the <see cref="ManagedStravaClientConfiguration"/> using the service provider.
    /// </param>
    /// <param name="configureResilience">
    /// An optional delegate that configures resilience behavior; when null, default resilience settings are used.
    /// </param>
    /// <returns>The same <see cref="IServiceCollection"/> instance for chaining.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="configureOptions"/> is null.</exception>
    /// <remarks>
    /// Registers the scoped configuration, the authentication client, token management with an in-memory token
    /// store, the resilience handler, the full-featured Strava HTTP client, and all individual Strava service
    /// implementations.
    /// </remarks>
    public static IServiceCollection AddManagedStravaClient(
        this IServiceCollection services,
        Action<ManagedStravaClientConfiguration, IServiceProvider> configureOptions,
        Action<StravaResilienceOptions>? configureResilience)
    {
        ArgumentNullException.ThrowIfNull(configureOptions);

        // Register the configuration object first so resilience can read from it.
        services.AddScoped<IStravaConfiguration>(provider =>
        {
            var config = new ManagedStravaClientConfiguration();
            configureOptions(config, provider);
            return config;
        });

        // Register the dedicated, lightweight client for authentication.
        services.AddHttpClient<IAuthenticationApiClient, AuthenticationApiClient>()
            .AddHttpMessageHandler<StravaResilienceHandler>();

        // Register core token management services
        services.AddStravaTokenManagement();

        // Register the main, full-featured Strava HTTP client
        services.AddStravaResilience(configureResilience);
        services.AddHttpClient<StravaHttpClient>()
            .AddHttpMessageHandler<StravaResilienceHandler>();
        services.AddScoped<IStravaHttpClient>(provider =>
        {
            var httpClient = provider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(StravaHttpClient));
            var logger = provider.GetRequiredService<ILogger<StravaHttpClient>>();
            var configuration = provider.GetRequiredService<IStravaConfiguration>();
            var tokenManager = provider.GetRequiredService<ITokenManager>();
            var tokenStore = provider.GetRequiredService<ITokenStore>();
            
            return StravaHttpClientFactory.Create(httpClient, logger, tokenManager, tokenStore, configuration);
        });
        
        // Register all individual services. The DI container will resolve their dependencies.
        services.AddScoped<IActivityService, ActivityService>();
        services.AddScoped<IAthleteService, AthleteService>();
        services.AddScoped<IClubService, ClubService>();
        services.AddScoped<IGearService, GearService>();
        services.AddScoped<IOAuthService, OAuthService>();
        services.AddScoped<IRouteService, RouteService>();
        services.AddScoped<ISegmentService, SegmentService>();
        services.AddScoped<ISegmentEffortService, SegmentEffortService>();
        services.AddScoped<ISubscriptionService, SubscriptionService>();
        services.AddScoped<IUploadService, UploadService>();

        // Register the main IStravaClient which now just aggregates the services
        services.AddScoped<IStravaClient, StravaClient>();

        return services;
    }
}
