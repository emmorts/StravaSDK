using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using StravaSDK.Activities;
using StravaSDK.Athletes;
using StravaSDK.Clients;
using StravaSDK.Clubs;
using StravaSDK.Gear;
using StravaSDK.OAuth;
using StravaSDK.Routes;
using StravaSDK.Segments;
using StravaSDK.Subscriptions;
using StravaSDK.TokenManagement;
using StravaSDK.Uploads;

namespace StravaSDK;

/// <summary>
/// Extension methods for registering StravaSDK services with dependency injection.
/// </summary>
public static class ServiceCollectionExtensions
{
    internal const string HttpClientName = "StravaSDK";

    /// <summary>
    /// Registers StravaSDK services with default <see cref="StravaClientOptions"/>.
    /// </summary>
    /// <param name="services">The service collection to add StravaSDK services to.</param>
    /// <returns>An <see cref="IStravaBuilder"/> for configuring token storage and HTTP client behavior.</returns>
    public static IStravaBuilder AddStrava(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        return services.AddStravaCore();
    }

    /// <summary>
    /// Registers StravaSDK services and configures <see cref="StravaClientOptions"/>.
    /// </summary>
    /// <param name="services">The service collection to add StravaSDK services to.</param>
    /// <param name="configure">Callback that configures <see cref="StravaClientOptions"/>.</param>
    /// <returns>An <see cref="IStravaBuilder"/> for configuring token storage and HTTP client behavior.</returns>
    public static IStravaBuilder AddStrava(
        this IServiceCollection services,
        Action<StravaClientOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        services.Configure(configure);
        return services.AddStravaCore();
    }

    /// <summary>
    /// Registers StravaSDK services and configures <see cref="StravaClientOptions"/> using the service provider.
    /// </summary>
    /// <param name="services">The service collection to add StravaSDK services to.</param>
    /// <param name="configure">Callback that configures <see cref="StravaClientOptions"/> using the <see cref="IServiceProvider"/>.</param>
    /// <returns>An <see cref="IStravaBuilder"/> for configuring token storage and HTTP client behavior.</returns>
    public static IStravaBuilder AddStrava(
        this IServiceCollection services,
        Action<StravaClientOptions, IServiceProvider> configure)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configure);

        services.AddSingleton<IConfigureOptions<StravaClientOptions>>(sp =>
            new ConfigureNamedOptions<StravaClientOptions>(
                Options.DefaultName,
                options => configure(options, sp)));

        return services.AddStravaCore();
    }

    /// <summary>
    /// Registers StravaSDK services and binds <see cref="StravaClientOptions"/> from the specified configuration section.
    /// </summary>
    /// <param name="services">The service collection to add StravaSDK services to.</param>
    /// <param name="configurationSection">The configuration section to bind to <see cref="StravaClientOptions"/>.</param>
    /// <returns>An <see cref="IStravaBuilder"/> for configuring token storage and HTTP client behavior.</returns>
    public static IStravaBuilder AddStrava(
        this IServiceCollection services,
        IConfiguration configurationSection)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configurationSection);

        services.AddOptions<StravaClientOptions>().Bind(configurationSection);
        return services.AddStravaCore();
    }

    private static StravaBuilder AddStravaCore(this IServiceCollection services)
    {
        services.AddOptions<StravaClientOptions>();
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IValidateOptions<StravaClientOptions>, StravaClientOptionsValidator>());

        services.TryAddSingleton(sp =>
        {
            var options = sp.GetRequiredService<IOptions<StravaClientOptions>>().Value;
            options.Validate();
            return options;
        });

        services.TryAddSingleton<RateLimitState>();
        services.TryAddSingleton(sp => sp.GetRequiredService<StravaClientOptions>().Resilience);
        services.TryAddTransient(sp =>
        {
            var logger = (sp.GetService<ILoggerFactory>() ?? NullLoggerFactory.Instance)
                .CreateLogger<StravaResilienceHandler>();
            var resilienceOptions = sp.GetRequiredService<StravaResilienceOptions>();
            var rateLimitState = sp.GetRequiredService<RateLimitState>();
            return new StravaResilienceHandler(logger, resilienceOptions, rateLimitState);
        });

        var httpClientBuilder = services.AddHttpClient(HttpClientName)
            .AddHttpMessageHandler<StravaResilienceHandler>();

        services.TryAddSingleton<IAuthenticationApiClient>(sp =>
        {
            var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
            var logger = (sp.GetService<ILoggerFactory>() ?? NullLoggerFactory.Instance)
                .CreateLogger<AuthenticationApiClient>();
            var options = sp.GetRequiredService<StravaClientOptions>();
            return new AuthenticationApiClient(() => httpClientFactory.CreateClient(HttpClientName), logger, options);
        });

        services.TryAddSingleton<TokenRefreshCoordinator>();
        services.TryAddSingleton<ITokenStore, MemoryTokenStore>();
        services.TryAddSingleton<ITokenManager>(sp =>
        {
            var tokenStore = sp.GetRequiredService<ITokenStore>();
            var authClient = sp.GetRequiredService<IAuthenticationApiClient>();
            var options = sp.GetRequiredService<StravaClientOptions>();
            var coordinator = sp.GetRequiredService<TokenRefreshCoordinator>();
            return new TokenManager(tokenStore, new OAuthService(options, authClient), coordinator);
        });

        services.TryAddSingleton<IStravaHttpClient>(sp =>
        {
            var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
            var logger = (sp.GetService<ILoggerFactory>() ?? NullLoggerFactory.Instance)
                .CreateLogger<StravaHttpClient>();
            var options = sp.GetRequiredService<StravaClientOptions>();
            var tokenManager = sp.GetRequiredService<ITokenManager>();
            var tokenStore = sp.GetRequiredService<ITokenStore>();
            var rateLimitState = sp.GetRequiredService<RateLimitState>();
            return new StravaHttpClient(
                () => httpClientFactory.CreateClient(HttpClientName),
                ownsHttpClient: false,
                ownedHttpClient: null,
                logger,
                tokenManager,
                tokenStore,
                options,
                rateLimitState);
        });

        services.TryAddSingleton<IStravaClient>(sp =>
        {
            var options = sp.GetRequiredService<StravaClientOptions>();
            var httpClient = sp.GetRequiredService<IStravaHttpClient>();
            if (httpClient is not StravaHttpClient concreteHttpClient)
            {
                throw new InvalidOperationException("IStravaHttpClient must be a StravaHttpClient when creating the default IStravaClient.");
            }

            var authClient = sp.GetRequiredService<IAuthenticationApiClient>();
            var tokenManager = sp.GetRequiredService<ITokenManager>();
            var rateLimitState = sp.GetRequiredService<RateLimitState>();
            var oAuthService = new OAuthService(options, authClient, tokenManager, options.EffectiveDefaultTokenKey);
            var subscriptions = new SubscriptionService(options, authClient);

            return new StravaClient(concreteHttpClient, oAuthService, subscriptions, tokenManager, rateLimitState);
        });

        services.TryAddSingleton(sp => sp.GetRequiredService<IStravaClient>().Activities);
        services.TryAddSingleton(sp => sp.GetRequiredService<IStravaClient>().Athletes);
        services.TryAddSingleton(sp => sp.GetRequiredService<IStravaClient>().Clubs);
        services.TryAddSingleton(sp => sp.GetRequiredService<IStravaClient>().Gear);
        services.TryAddSingleton(sp => sp.GetRequiredService<IStravaClient>().OAuth);
        services.TryAddSingleton(sp => sp.GetRequiredService<IStravaClient>().Routes);
        services.TryAddSingleton(sp => sp.GetRequiredService<IStravaClient>().Segments);
        services.TryAddSingleton(sp => sp.GetRequiredService<IStravaClient>().SegmentEfforts);
        services.TryAddSingleton(sp => sp.GetRequiredService<IStravaClient>().Subscriptions);
        services.TryAddSingleton(sp => sp.GetRequiredService<IStravaClient>().Uploads);

        return new StravaBuilder(services, httpClientBuilder);
    }

    private sealed class StravaBuilder(IServiceCollection services, IHttpClientBuilder httpClientBuilder) : IStravaBuilder
    {
        public IServiceCollection Services { get; } = services;
        public IHttpClientBuilder HttpClientBuilder { get; } = httpClientBuilder;

        public IStravaBuilder UseTokenStore<TTokenStore>(ServiceLifetime lifetime = ServiceLifetime.Singleton)
            where TTokenStore : class, ITokenStore
        {
            Services.RemoveAll<ITokenStore>();

            if (lifetime == ServiceLifetime.Singleton)
            {
                Services.AddSingleton<ITokenStore, TTokenStore>();
            }
            else
            {
                Services.TryAdd(new ServiceDescriptor(typeof(TTokenStore), typeof(TTokenStore), lifetime));
                Services.AddSingleton<ITokenStore>(sp =>
                    new ScopedTokenStoreAdapter<TTokenStore>(sp.GetRequiredService<IServiceScopeFactory>()));
            }

            return this;
        }

        public IStravaBuilder ConfigureHttpClient(Action<HttpClient> configureClient)
        {
            ArgumentNullException.ThrowIfNull(configureClient);
            HttpClientBuilder.ConfigureHttpClient(configureClient);
            return this;
        }

        public IStravaBuilder ConfigureHttpClient(Action<IServiceProvider, HttpClient> configureClient)
        {
            ArgumentNullException.ThrowIfNull(configureClient);
            HttpClientBuilder.ConfigureHttpClient(configureClient);
            return this;
        }
    }
}
