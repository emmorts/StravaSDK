using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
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
using StravaSDK.TokenManagement;
using StravaSDK.Uploads;

namespace StravaSDK;

/// <summary>
/// Extension methods for registering Strava client services with dependency injection.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds a Strava client with OAuth2 configuration for full authorization flow.
    /// </summary>
    /// <param name="services">The service collection to add the client to.</param>
    /// <param name="configureOptions">Callback that configures the OAuth2 client credentials.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddStravaClient(this IServiceCollection services, Action<OAuth2StravaClientConfiguration> configureOptions)
    {
        return services.AddStravaClient((config, _) => configureOptions(config));
    }

    /// <summary>
    /// Adds a Strava client with OAuth2 configuration for full authorization flow.
    /// </summary>
    /// <param name="services">The service collection to add the client to.</param>
    /// <param name="configureOptions">Callback that configures the OAuth2 client credentials using the current service provider.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddStravaClient(this IServiceCollection services, Action<OAuth2StravaClientConfiguration, IServiceProvider> configureOptions)
    {
        return services.AddStravaClient(configureOptions, configureResilience: null);
    }

    /// <summary>
    /// Adds a Strava client with OAuth2 configuration for full authorization flow and custom resilience options.
    /// </summary>
    /// <param name="services">The service collection to add the client to.</param>
    /// <param name="configureOptions">Callback that configures the OAuth2 client credentials using the current service provider.</param>
    /// <param name="configureResilience">Optional callback that customizes retry behavior; when <c>null</c>, configuration defaults are used.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddStravaClient(
        this IServiceCollection services,
        Action<OAuth2StravaClientConfiguration, IServiceProvider> configureOptions,
        Action<StravaResilienceOptions>? configureResilience)
    {
        services.AddManagedStravaClient((config, serviceProvider) =>
        {
            var oauth2Config = new OAuth2StravaClientConfiguration();
            configureOptions(oauth2Config, serviceProvider);
            config.ClientId = oauth2Config.ClientId;
            config.ClientSecret = oauth2Config.ClientSecret;
            config.RedirectUri = oauth2Config.RedirectUri;
            config.RequestsPerFifteenMinutes = oauth2Config.RequestsPerFifteenMinutes;
            config.RequestsPerDay = oauth2Config.RequestsPerDay;
        }, configureResilience);
        
        return services;
    }
    
    /// <summary>
    /// Adds a Strava client with direct token configuration for simple scenarios or testing.
    /// Does NOT support automatic token refresh. For refresh, use AddStravaClientWithTokenRefresh.
    /// </summary>
    /// <param name="services">The service collection to add the client to.</param>
    /// <param name="configureOptions">Callback that configures the access token and rate limits.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddStravaClientWithToken(this IServiceCollection services, Action<TokenStravaClientConfiguration> configureOptions)
    {
        return services.AddStravaClientWithToken((config, _) => configureOptions(config));
    }

    /// <summary>
    /// Adds a Strava client with direct token configuration for simple scenarios or testing.
    /// Does NOT support automatic token refresh. For refresh, use AddStravaClientWithTokenRefresh.
    /// </summary>
    /// <param name="services">The service collection to add the client to.</param>
    /// <param name="configureOptions">Callback that configures the access token and rate limits using the current service provider.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddStravaClientWithToken(this IServiceCollection services, Action<TokenStravaClientConfiguration, IServiceProvider> configureOptions)
    {
        return services.AddStravaClientWithToken(configureOptions, configureResilience: null);
    }

    /// <summary>
    /// Adds a Strava client with direct token configuration and custom resilience options.
    /// Does NOT support automatic token refresh. For refresh, use AddStravaClientWithTokenRefresh.
    /// </summary>
    /// <param name="services">The service collection to add the client to.</param>
    /// <param name="configureOptions">Callback that configures the access token and rate limits using the current service provider.</param>
    /// <param name="configureResilience">Optional callback that customizes retry behavior; when <c>null</c>, configuration defaults are used.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddStravaClientWithToken(
        this IServiceCollection services,
        Action<TokenStravaClientConfiguration, IServiceProvider> configureOptions,
        Action<StravaResilienceOptions>? configureResilience)
    {
        // Register the configuration object first so resilience can read from it.
        services.AddScoped<IStravaConfiguration>(provider =>
        {
            var config = new TokenStravaClientConfiguration();
            configureOptions(config, provider);
            return config;
        });

        // This method registers a simpler StravaHttpClient that doesn't include the token manager.
        services.AddStravaResilience(configureResilience);
        services.AddHttpClient<StravaHttpClient>()
            .AddHttpMessageHandler<StravaResilienceHandler>();
        
        services.AddScoped<IStravaHttpClient>(provider =>
        {
            var httpClient = provider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(StravaHttpClient));
            var logger = provider.GetRequiredService<ILogger<StravaHttpClient>>();
            var configuration = provider.GetRequiredService<IStravaConfiguration>();
            
            // Note: tokenManager and tokenStore are null, disabling automatic refresh.
            return StravaHttpClientFactory.Create(httpClient, logger, null, null, configuration);
        });
        
        // Register the lightweight auth client for services that need it (like SubscriptionService).
        services.AddHttpClient<IAuthenticationApiClient, AuthenticationApiClient>()
            .AddHttpMessageHandler<StravaResilienceHandler>();
    
        // Register all services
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

        // Register the main IStravaClient
        services.AddScoped<IStravaClient, StravaClient>();
        
        return services;
    }
    
    /// <summary>
    /// Adds a Strava client with direct token configuration and manual refresh support via IStravaHttpClient.RefreshTokenAsync().
    /// </summary>
    /// <param name="services">The service collection to add the client to.</param>
    /// <param name="configureOptions">Callback that configures the access token, refresh token, and rate limits.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddStravaClientWithTokenRefresh(this IServiceCollection services, Action<TokenStravaClientConfiguration> configureOptions)
    {
        return services.AddStravaClientWithTokenRefresh((config, _) => configureOptions(config));
    }

    /// <summary>
    /// Adds a Strava client with direct token configuration and manual refresh support via IStravaHttpClient.RefreshTokenAsync().
    /// </summary>
    /// <param name="services">The service collection to add the client to.</param>
    /// <param name="configureOptions">Callback that configures the access token, refresh token, and rate limits using the current service provider.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddStravaClientWithTokenRefresh(this IServiceCollection services, Action<TokenStravaClientConfiguration, IServiceProvider> configureOptions)
    {
        return services.AddStravaClientWithTokenRefresh(configureOptions, configureResilience: null);
    }

    /// <summary>
    /// Adds a Strava client with direct token configuration, manual refresh support, and custom resilience options.
    /// </summary>
    /// <param name="services">The service collection to add the client to.</param>
    /// <param name="configureOptions">Callback that configures the access token, refresh token, and rate limits using the current service provider.</param>
    /// <param name="configureResilience">Optional callback that customizes retry behavior; when <c>null</c>, configuration defaults are used.</param>
    /// <returns>The same service collection, for chaining.</returns>
    public static IServiceCollection AddStravaClientWithTokenRefresh(
        this IServiceCollection services,
        Action<TokenStravaClientConfiguration, IServiceProvider> configureOptions,
        Action<StravaResilienceOptions>? configureResilience)
    {
        // Forward to the main managed client registration
        services.AddManagedStravaClient((config, sp) =>
        {
            var tokenConfig = new TokenStravaClientConfiguration();
            configureOptions(tokenConfig, sp);
            
            // Map properties from TokenStravaClientConfiguration to ManagedStravaClientConfiguration
            config.ClientId = tokenConfig.ClientId;
            config.ClientSecret = tokenConfig.ClientSecret;
            config.AccessToken = tokenConfig.AccessToken;
            config.RefreshToken = tokenConfig.RefreshToken;
            config.ExpiresAt = tokenConfig.ExpiresAt;
            config.RedirectUri = tokenConfig.RedirectUri;
            config.RequestsPerFifteenMinutes = tokenConfig.RequestsPerFifteenMinutes;
            config.RequestsPerDay = tokenConfig.RequestsPerDay;
        }, configureResilience);

        return services;
    }

    /// <summary>
    /// Registers the rate-limit state and resilience handler, and resolves the resilience options
    /// from the configuration registered in a new scope, applying the optional callback on top.
    /// </summary>
    /// <param name="services">The service collection to add the resilience services to.</param>
    /// <param name="configureResilience">Optional callback that customizes retry behavior.</param>
    /// <returns>The same service collection, for chaining.</returns>
    internal static IServiceCollection AddStravaResilience(
        this IServiceCollection services,
        Action<StravaResilienceOptions>? configureResilience = null)
    {
        services.AddSingleton<RateLimitState>();
        services.AddSingleton(provider =>
        {
            using var scope = provider.CreateScope();
            var configuration = scope.ServiceProvider.GetRequiredService<IStravaConfiguration>();
            var options = configuration.ResilienceOptions;
            configureResilience?.Invoke(options);
            return options;
        });
        services.AddTransient<StravaResilienceHandler>();

        return services;
    }
}