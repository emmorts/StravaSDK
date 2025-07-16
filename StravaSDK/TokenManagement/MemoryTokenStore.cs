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
    public Task StoreTokenAsync(string userId, OAuthToken token, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(userId);
        ArgumentNullException.ThrowIfNull(token);

        _tokens.AddOrUpdate(userId, token, (_, _) => token);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task<OAuthToken?> GetTokenAsync(string userId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(userId);

        _tokens.TryGetValue(userId, out var token);
        return Task.FromResult(token);
    }

    /// <inheritdoc />
    public Task RemoveTokenAsync(string userId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(userId);

        _tokens.TryRemove(userId, out _);
        return Task.CompletedTask;
    }
}