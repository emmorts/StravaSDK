using System.Collections.Concurrent;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Common;

namespace StravaSDK.TokenManagement;

internal enum RefreshCoalesceMode
{
    Valid,
    Force
}

/// <summary>
/// Coordinates refresh-in-flight coalescing and caches terminal refresh failures.
/// </summary>
public sealed class TokenRefreshCoordinator
{
    private static readonly TimeSpan FailureCacheDuration = TimeSpan.FromMinutes(1);

    private readonly ConcurrentDictionary<string, Task<string>> _refreshInFlight = new();
    private readonly ConcurrentDictionary<string, CachedFailure> _failureCache = new();
    private readonly ConcurrentDictionary<string, long> _storeGenerations = new();

    public bool TryGetCachedFailure(string key, out TokenRefreshException exception)
    {
        PruneExpiredFailures();

        if (_failureCache.TryGetValue(key, out var cached) && cached.ExpiresAt > DateTimeOffset.UtcNow)
        {
            exception = cached.Exception;
            return true;
        }

        if (cached is not null)
        {
            _failureCache.TryRemove(key, out _);
        }

        exception = null!;
        return false;
    }

    public void CacheFailure(string key, TokenRefreshException exception)
    {
        PruneExpiredFailures();
        _failureCache[key] = new CachedFailure(exception, DateTimeOffset.UtcNow.Add(FailureCacheDuration));
    }

    public void ClearFailure(string key) => _failureCache.TryRemove(key, out _);

    public long GetStoreGeneration(string key) => _storeGenerations.GetOrAdd(key, 0);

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
            if (_refreshInFlight.TryGetValue(coalesceKey, out var existingTask))
            {
                return await existingTask.ConfigureAwait(false);
            }

            var refreshTask = refreshOperation(cancellationToken);
            if (_refreshInFlight.TryAdd(coalesceKey, refreshTask))
            {
                try
                {
                    return await refreshTask.ConfigureAwait(false);
                }
                finally
                {
                    _refreshInFlight.TryRemove(coalesceKey, out _);
                }
            }
        }
    }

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
