using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StravaSDK.Activities;
using StravaSDK.Athletes;
using StravaSDK.Clients;
using StravaSDK.Clubs;
using StravaSDK.Configuration;
using StravaSDK.OAuth;
using StravaSDK.Routes;
using StravaSDK.Segments;
using StravaSDK.Subscriptions;
using StravaSDK.TokenManagement;
using StravaSDK.Uploads;

namespace StravaSDK;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds a Strava client with OAuth2 configuration for full authorization flow.
    /// </summary>
    public static IServiceCollection AddStravaClient(this IServiceCollection services, Action<OAuth2StravaClientConfiguration> configureOptions)
    {
        return services.AddStravaClient((config, _) => configureOptions(config));
    }

    /// <summary>
    /// Adds a Strava client with OAuth2 configuration for full authorization flow.
    /// </summary>
    public static IServiceCollection AddStravaClient(this IServiceCollection services, Action<OAuth2StravaClientConfiguration, IServiceProvider> configureOptions)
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
        });
        
        return services;
    }
    
    /// <summary>
    /// Adds a Strava client with direct token configuration for simple scenarios or testing.
    /// Does NOT support automatic token refresh. For refresh, use AddStravaClientWithTokenRefresh.
    /// </summary>
    public static IServiceCollection AddStravaClientWithToken(this IServiceCollection services, Action<TokenStravaClientConfiguration> configureOptions)
    {
        return services.AddStravaClientWithToken((config, _) => configureOptions(config));
    }

    /// <summary>
    /// Adds a Strava client with direct token configuration for simple scenarios or testing.
    /// Does NOT support automatic token refresh. For refresh, use AddStravaClientWithTokenRefresh.
    /// </summary>
    public static IServiceCollection AddStravaClientWithToken(this IServiceCollection services, Action<TokenStravaClientConfiguration, IServiceProvider> configureOptions)
    {
        // This method registers a simpler StravaHttpClient that doesn't include the token manager.
        services.AddHttpClient<StravaHttpClient>();
        
        services.AddScoped<IStravaHttpClient>(provider =>
        {
            var httpClient = provider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(StravaHttpClient));
            var logger = provider.GetRequiredService<ILogger<StravaHttpClient>>();
            var configuration = provider.GetRequiredService<IStravaConfiguration>();
            
            // Note: tokenManager and tokenStore are null, disabling automatic refresh.
            return StravaHttpClientFactory.Create(httpClient, logger, null, null, configuration);
        });
        
        services.AddScoped<IStravaConfiguration>(provider =>
        {
            var config = new TokenStravaClientConfiguration();
            configureOptions(config, provider);
            return config;
        });
        
        // Register the lightweight auth client for services that need it (like SubscriptionService).
        services.AddHttpClient<IAuthenticationApiClient, AuthenticationApiClient>();
    
        // Register all services
        services.AddScoped<IActivityService, ActivityService>();
        services.AddScoped<IAthleteService, AthleteService>();
        services.AddScoped<IClubService, ClubService>();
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
    public static IServiceCollection AddStravaClientWithTokenRefresh(this IServiceCollection services, Action<TokenStravaClientConfiguration> configureOptions)
    {
        return services.AddStravaClientWithTokenRefresh((config, _) => configureOptions(config));
    }

    /// <summary>
    /// Adds a Strava client with direct token configuration and manual refresh support via IStravaHttpClient.RefreshTokenAsync().
    /// </summary>
    public static IServiceCollection AddStravaClientWithTokenRefresh(this IServiceCollection services, Action<TokenStravaClientConfiguration, IServiceProvider> configureOptions)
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
            config.RedirectUri = tokenConfig.RedirectUri;
            config.RequestsPerFifteenMinutes = tokenConfig.RequestsPerFifteenMinutes;
            config.RequestsPerDay = tokenConfig.RequestsPerDay;
        });

        return services;
    }
}