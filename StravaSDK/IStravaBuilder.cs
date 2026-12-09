using Microsoft.Extensions.DependencyInjection;
using StravaSDK.TokenManagement;

namespace StravaSDK;

/// <summary>
/// Builder returned by <see cref="ServiceCollectionExtensions.AddStrava(IServiceCollection)"/> for customizing
/// Strava SDK dependency-injection registrations.
/// </summary>
public interface IStravaBuilder
{
    /// <summary>
    /// Gets the underlying <see cref="IServiceCollection"/>.
    /// </summary>
    IServiceCollection Services { get; }

    /// <summary>
    /// Gets the <see cref="IHttpClientBuilder"/> for the named Strava <see cref="HttpClient"/> pipeline.
    /// </summary>
    IHttpClientBuilder HttpClientBuilder { get; }

    /// <summary>
    /// Registers a custom <see cref="ITokenStore"/> implementation, replacing the default in-memory store.
    /// </summary>
    /// <typeparam name="TTokenStore">The <see cref="ITokenStore"/> implementation type.</typeparam>
    /// <param name="lifetime">
    /// The service lifetime of <typeparamref name="TTokenStore"/>. Defaults to <see cref="ServiceLifetime.Singleton"/>.
    /// When <see cref="ServiceLifetime.Scoped"/> or <see cref="ServiceLifetime.Transient"/> is specified,
    /// the SDK automatically wraps it so singleton token management resolves a fresh scope per store operation.
    /// </param>
    /// <returns>The same builder, for chaining.</returns>
    IStravaBuilder UseTokenStore<TTokenStore>(ServiceLifetime lifetime = ServiceLifetime.Singleton)
        where TTokenStore : class, ITokenStore;

    /// <summary>
    /// Configures the underlying <see cref="HttpClient"/> used by StravaSDK.
    /// </summary>
    /// <param name="configureClient">A delegate used to configure the <see cref="HttpClient"/>.</param>
    /// <returns>The same builder, for chaining.</returns>
    IStravaBuilder ConfigureHttpClient(Action<HttpClient> configureClient);

    /// <summary>
    /// Configures the underlying <see cref="HttpClient"/> used by StravaSDK with access to the service provider.
    /// </summary>
    /// <param name="configureClient">A delegate used to configure the <see cref="HttpClient"/>.</param>
    /// <returns>The same builder, for chaining.</returns>
    IStravaBuilder ConfigureHttpClient(Action<IServiceProvider, HttpClient> configureClient);
}
