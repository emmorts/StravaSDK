using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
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
using StravaSDK.Uploads;

namespace StravaSDK.TokenManagement;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddStravaTokenManagement(this IServiceCollection services)
    {
        return services.AddStravaTokenManagement<MemoryTokenStore>();
    }

    public static IServiceCollection AddStravaTokenManagement<TTokenStore>(this IServiceCollection services)
        where TTokenStore : class, ITokenStore
    {
        services.TryAddScoped<ITokenStore, TTokenStore>();
        services.TryAddScoped<ITokenManager, TokenManager>();
        
        return services;
    }

    public static IServiceCollection AddManagedStravaClient(
        this IServiceCollection services,
        Action<ManagedStravaClientConfiguration, IServiceProvider> configureOptions)
    {
        ArgumentNullException.ThrowIfNull(configureOptions);

        // Register the dedicated, lightweight client for authentication.
        services.AddHttpClient<IAuthenticationApiClient, AuthenticationApiClient>();

        // Register core token management services
        services.AddStravaTokenManagement();

        // Register the main, full-featured Strava HTTP client
        services.AddHttpClient<StravaHttpClient>();
        services.AddScoped<IStravaHttpClient>(provider =>
        {
            var httpClient = provider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(StravaHttpClient));
            var logger = provider.GetRequiredService<ILogger<StravaHttpClient>>();
            var configuration = provider.GetRequiredService<IStravaConfiguration>();
            var tokenManager = provider.GetRequiredService<ITokenManager>();
            var tokenStore = provider.GetRequiredService<ITokenStore>();
            
            return StravaHttpClientFactory.Create(httpClient, logger, tokenManager, tokenStore, configuration);
        });

        // Register the configuration object.
        services.AddScoped<IStravaConfiguration>(provider =>
        {
            var config = new ManagedStravaClientConfiguration();
            configureOptions(config, provider);
            return config;
        });
        
        // Register all individual services. The DI container will resolve their dependencies.
        services.AddScoped<IActivityService, ActivityService>();
        services.AddScoped<IAthleteService, AthleteService>();
        services.AddScoped<IClubService, ClubService>();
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