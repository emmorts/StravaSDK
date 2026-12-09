using Microsoft.Extensions.DependencyInjection;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Adapts a scoped or transient <see cref="ITokenStore"/> implementation for safe use from a singleton <see cref="ITokenManager"/>.
/// </summary>
/// <typeparam name="TStore">The underlying <see cref="ITokenStore"/> service type.</typeparam>
internal sealed class ScopedTokenStoreAdapter<TStore>(IServiceScopeFactory scopeFactory) : ITokenStore
    where TStore : class, ITokenStore
{
    public async Task StoreTokenAsync(string key, OAuthToken token, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<TStore>();
        await store.StoreTokenAsync(key, token, cancellationToken).ConfigureAwait(false);
    }

    public async Task<OAuthToken?> GetTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<TStore>();
        return await store.GetTokenAsync(key, cancellationToken).ConfigureAwait(false);
    }

    public async Task RemoveTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<TStore>();
        await store.RemoveTokenAsync(key, cancellationToken).ConfigureAwait(false);
    }

    public async Task<bool> HasTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var store = scope.ServiceProvider.GetRequiredService<TStore>();
        return await store.HasTokenAsync(key, cancellationToken).ConfigureAwait(false);
    }
}
