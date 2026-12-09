using System.Collections.Concurrent;
using StravaSDK.Clients.Exceptions;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Selects whether a coalesced refresh only refreshes an expired token or forces a refresh.
/// </summary>
internal enum RefreshCoalesceMode
{
    Valid,
    Force
}

/// <summary>
/// Coordinates refresh-in-flight coalescing and caches terminal refresh failures.
/// </summary>
/// <remarks>
/// All state is keyed by the token key and held in thread-safe collections, so the coordinator can be
/// shared across concurrent requests.
/// </remarks>
public sealed class TokenRefreshCoordinator
{
    private static readonly TimeSpan FailureCacheDuration = TimeSpan.FromMinutes(1);

    private readonly ConcurrentDictionary<string, Lazy<Task<string>>> _refreshInFlight = new();
    private readonly ConcurrentDictionary<string, CachedFailure> _failureCache = new();
    private readonly ConcurrentDictionary<string, long> _storeGenerations = new();

    /// <summary>
    /// Tries to retrieve a recently cached terminal refresh failure for the specified key.
    /// </summary>
    /// <param name="key">The unique identifier for the token.</param>
    /// <param name="exception">
    /// When this method returns true, contains the cached <see cref="TokenRefreshException"/>;
    /// otherwise, null.
    /// </param>
    /// <returns>True when a non-expired failure is cached for <paramref name="key"/>; otherwise, false.</returns>
    /// <remarks>Cached failures live for one minute, after which a refresh is attempted again.</remarks>
    public bool TryGetCachedFailure(string key, out TokenRefreshException exception)
    {
        if (_failureCache.TryGetValue(key, out var cached))
        {
            if (cached.ExpiresAt > DateTimeOffset.UtcNow)
            {
                exception = cached.Exception;
                return true;
            }

            _failureCache.TryRemove(new KeyValuePair<string, CachedFailure>(key, cached));
        }

        exception = null!;
        return false;
    }

    /// <summary>
    /// Caches a terminal refresh failure for the specified key so that repeated calls fail fast.
    /// </summary>
    /// <param name="key">The unique identifier for the token.</param>
    /// <param name="exception">The <see cref="TokenRefreshException"/> to cache.</param>
    public void CacheFailure(string key, TokenRefreshException exception)
    {
        PruneExpiredFailures();
        _failureCache[key] = new CachedFailure(exception, DateTimeOffset.UtcNow.Add(FailureCacheDuration));
    }

    /// <summary>
    /// Removes any cached refresh failure for the specified key.
    /// </summary>
    /// <param name="key">The unique identifier for the token.</param>
    public void ClearFailure(string key) => _failureCache.TryRemove(key, out _);

    /// <summary>
    /// Gets the current store generation for the specified key.
    /// </summary>
    /// <param name="key">The unique identifier for the token.</param>
    /// <returns>
    /// The generation, which starts at zero and is incremented whenever a caller stores a token directly.
    /// A refresh must not overwrite a token stored after its refresh began.
    /// </returns>
    public long GetStoreGeneration(string key) => _storeGenerations.GetOrAdd(key, 0);

    /// <summary>
    /// Increments the store generation for the specified key.
    /// </summary>
    /// <param name="key">The unique identifier for the token.</param>
    /// <returns>The incremented store generation.</returns>
    /// <remarks>Call this when storing a token directly so that a concurrent refresh does not overwrite it.</remarks>
    public long BumpStoreGeneration(string key) =>
        _storeGenerations.AddOrUpdate(key, 1, static (_, generation) => unchecked(generation + 1));

    internal async Task<string> CoalesceRefreshAsync(
        string key,
        RefreshCoalesceMode mode,
        Func<CancellationToken, Task<string>> refreshOperation,
        CancellationToken cancellationToken)
    {
        var coalesceKey = GetCoalesceKey(key, mode);

        while (true)
        {
            var created = new Lazy<Task<string>>(
                () => RunRefreshAsync(coalesceKey, refreshOperation),
                LazyThreadSafetyMode.ExecutionAndPublication);

            var inFlight = _refreshInFlight.GetOrAdd(coalesceKey, created);
            var task = inFlight.Value;

            if (task.IsCompleted)
            {
                _refreshInFlight.TryRemove(new KeyValuePair<string, Lazy<Task<string>>>(coalesceKey, inFlight));
                if (ReferenceEquals(inFlight, created))
                {
                    return await task.WaitAsync(cancellationToken).ConfigureAwait(false);
                }

                continue;
            }

            return await task.WaitAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<string> RunRefreshAsync(
        string coalesceKey,
        Func<CancellationToken, Task<string>> refreshOperation)
    {
        try
        {
            return await refreshOperation(CancellationToken.None).ConfigureAwait(false);
        }
        finally
        {
            _refreshInFlight.TryRemove(coalesceKey, out _);
        }
    }

    /// <summary>
    /// Removes all coordination state for the specified key: in-flight refreshes, cached failures,
    /// and the store generation.
    /// </summary>
    /// <param name="key">The unique identifier for the token.</param>
    public void ClearKey(string key)
    {
        _refreshInFlight.TryRemove(GetCoalesceKey(key, RefreshCoalesceMode.Valid), out _);
        _refreshInFlight.TryRemove(GetCoalesceKey(key, RefreshCoalesceMode.Force), out _);
        ClearFailure(key);
        _storeGenerations.TryRemove(key, out _);
    }

    internal static bool IsTerminalRefreshFailure(StravaHttpException exception)
    {
        if (exception is not StravaBadRequestException { Fault: { } fault })
        {
            return false;
        }

        if (string.Equals(fault.Error, "invalid_grant", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        return fault.Errors?.Any(error =>
            string.Equals(error.Code, "invalid", StringComparison.OrdinalIgnoreCase) &&
            string.Equals(error.Field, "refresh_token", StringComparison.OrdinalIgnoreCase)) == true;
    }

    private static string GetCoalesceKey(string key, RefreshCoalesceMode mode) => $"{key}:{mode}";

    private void PruneExpiredFailures()
    {
        var now = DateTimeOffset.UtcNow;

        foreach (var entry in _failureCache)
        {
            if (entry.Value.ExpiresAt <= now)
            {
                _failureCache.TryRemove(entry.Key, out _);
            }
        }
    }

    private sealed record CachedFailure(TokenRefreshException Exception, DateTimeOffset ExpiresAt);
}
