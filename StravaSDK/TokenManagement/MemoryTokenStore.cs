using System.Collections.Concurrent;

namespace StravaSDK.TokenManagement;

/// <summary>
/// In-memory implementation of ITokenStore for development and testing purposes.
/// </summary>
/// <remarks>
/// This implementation stores tokens in memory and will lose all tokens when the application restarts.
/// For production use, consider implementing a persistent token store.
/// </remarks>
public sealed class MemoryTokenStore : ITokenStore
{
    private readonly ConcurrentDictionary<string, OAuthToken> _tokens = new();

    /// <inheritdoc />
    public Task StoreTokenAsync(string key, OAuthToken token, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        ArgumentNullException.ThrowIfNull(token);

        _tokens.AddOrUpdate(key, token, (_, _) => token);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<OAuthToken?> GetTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        _tokens.TryGetValue(key, out var token);
        return Task.FromResult(token);
    }

    /// <inheritdoc />
    public Task RemoveTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        _tokens.TryRemove(key, out _);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<bool> HasTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        return Task.FromResult(_tokens.ContainsKey(key));
    }
}