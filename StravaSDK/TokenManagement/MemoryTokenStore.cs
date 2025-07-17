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
    public Task StoreTokenAsync(string clientId, OAuthToken token, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(clientId);
        ArgumentNullException.ThrowIfNull(token);

        _tokens.AddOrUpdate(clientId, token, (_, _) => token);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<OAuthToken?> GetTokenAsync(string clientId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(clientId);

        _tokens.TryGetValue(clientId, out var token);
        return Task.FromResult(token);
    }

    /// <inheritdoc />
    public Task RemoveTokenAsync(string clientId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(clientId);

        _tokens.TryRemove(clientId, out _);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<bool> HasTokenAsync(string clientId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(clientId);

        return Task.FromResult(_tokens.ContainsKey(clientId));
    }
}