using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.OAuth;
using StravaSDK.TokenManagement;

namespace StravaSDK;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds a Strava client with OAuth2 configuration for full authorization flow.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configureOptions">The configuration action.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddStravaClient(this IServiceCollection services, Action<OAuth2StravaClientConfiguration> configureOptions)
    {
        services.AddManagedStravaClient(config =>
        {
            var oauth2Config = new OAuth2StravaClientConfiguration();
            configureOptions(oauth2Config);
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
    /// Supports automatic token refresh when RefreshToken is provided.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configureOptions">The configuration action.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddStravaClientWithToken(this IServiceCollection services, Action<TokenStravaClientConfiguration> configureOptions)
    {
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
            
            return new StravaHttpClient(httpClient, logger, null, null, configuration);
        });
        
        services.AddScoped<StravaClientFactory>();
        
        services.AddScoped<IStravaConfiguration>(provider =>
        {
            var config = new TokenStravaClientConfiguration();
            configureOptions(config);
            return config;
        });
        
        services.AddScoped<IStravaClient>(provider =>
        {
            var clientFactory = provider.GetRequiredService<StravaClientFactory>();
            return clientFactory.Create<TokenStravaClientConfiguration>(builder =>
            {
                configureOptions(builder.Build());
            });
        });
        
        return services;
    }
    
    /// <summary>
    /// Adds a Strava client with direct token configuration and manual refresh support.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configureOptions">The configuration action.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddStravaClientWithTokenRefresh(this IServiceCollection services, Action<TokenStravaClientConfiguration> configureOptions)
    {
        // Add token management services for manual refresh support
        services.AddStravaTokenManagement();
        
        // Add OAuth service for token refresh operations
        services.AddScoped<IOAuthService, OAuth.OAuthService>();
        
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
        
        services.AddScoped<StravaClientFactory>();
        
        services.AddScoped<IStravaConfiguration>(provider =>
        {
            var config = new TokenStravaClientConfiguration();
            configureOptions(config);
            return config;
        });
        
        services.AddScoped<IStravaClient>(provider =>
        {
            var clientFactory = provider.GetRequiredService<StravaClientFactory>();
            return clientFactory.Create<TokenStravaClientConfiguration>(builder =>
            {
                configureOptions(builder.Build());
            });
        });
        
        return services;
    }
    
    /// <summary>
    /// Adds a Strava client with managed token configuration (internal use).
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configureOptions">The configuration action.</param>
    /// <returns>The service collection for method chaining.</returns>
    internal static IServiceCollection AddStravaClientWithManagedConfig(this IServiceCollection services, Action<ManagedStravaClientConfiguration> configureOptions)
    {
        services.AddHttpClient<IStravaHttpClient, StravaHttpClient>((provider, client) =>
        {
            // Configure the HttpClient if needed
        });
        
        services.AddScoped<IStravaHttpClient>(provider =>
        {
            var httpClientFactory = provider.GetRequiredService<IHttpClientFactory>();
            var httpClient = httpClientFactory.CreateClient(nameof(StravaHttpClient));
            var logger = provider.GetRequiredService<ILogger<StravaHttpClient>>();
            var tokenManager = provider.GetService<ITokenManager>();
            var configuration = provider.GetService<IStravaConfiguration>();
            
            return new StravaHttpClient(httpClient, logger, tokenManager, configuration);
        });
        
        services.AddScoped<StravaClientFactory>();
        
        services.AddManagedStravaClient(configureOptions);
        
        return services;
    }
}