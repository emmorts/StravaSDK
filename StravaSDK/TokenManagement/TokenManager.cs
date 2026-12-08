using StravaSDK.Clients.Exceptions;
using StravaSDK.OAuth;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Default implementation of <see cref="ITokenManager"/> that handles token storage and automatic refresh.
/// </summary>
/// <remarks>
/// <para>
/// A token is refreshed when it has expired or is within five minutes of expiring. Concurrent refreshes
/// of the same kind for the same key are coalesced into a single call to Strava.
/// </para>
/// <para>
/// When Strava rejects the refresh token as invalid, the stored token is removed, the failure is cached
/// for one minute, and a <see cref="TokenRefreshException"/> is thrown indicating that the athlete must
/// authorize the application again. Other refresh errors are reported as <see cref="TokenRefreshException"/>
/// but leave the stored token in place so a later attempt can succeed.
/// </para>
/// </remarks>
public sealed class TokenManager : ITokenManager
{
    private readonly ITokenStore _tokenStore;
    private readonly IOAuthService _oauthService;
    private readonly TokenRefreshCoordinator _refreshCoordinator;

    /// <summary>
    /// Initializes a new instance of the TokenManager class.
    /// </summary>
    /// <param name="tokenStore">The token store implementation.</param>
    /// <param name="oauthService">The OAuth service used to refresh tokens.</param>
    /// <param name="refreshCoordinator">The coordinator that coalesces in-flight refreshes and caches terminal failures.</param>
    /// <exception cref="ArgumentNullException">Thrown when any argument is null.</exception>
    public TokenManager(
        ITokenStore tokenStore,
        IOAuthService oauthService,
        TokenRefreshCoordinator refreshCoordinator)
    {
        _tokenStore = tokenStore ?? throw new ArgumentNullException(nameof(tokenStore));
        _oauthService = oauthService ?? throw new ArgumentNullException(nameof(oauthService));
        _refreshCoordinator = refreshCoordinator ?? throw new ArgumentNullException(nameof(refreshCoordinator));
    }

    /// <inheritdoc />
    public async Task<string> GetValidAccessTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        if (_refreshCoordinator.TryGetCachedFailure(key, out var cachedFailure))
        {
            throw cachedFailure;
        }

        var token = await _tokenStore.GetTokenAsync(key, cancellationToken);
        if (token is null)
        {
            throw new TokenNotFoundException($"No token found for client: {key}");
        }

        if (token is { IsExpired: false, IsNearExpiration: false })
        {
            return token.AccessToken;
        }

        return await _refreshCoordinator.CoalesceRefreshAsync(
            key,
            RefreshCoalesceMode.Valid,
            ct => RefreshIfNeededAsync(key, ct),
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task StoreTokenAsync(string key, OAuthToken token, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        ArgumentNullException.ThrowIfNull(token);

        _refreshCoordinator.BumpStoreGeneration(key);
        _refreshCoordinator.ClearFailure(key);
        await _tokenStore.StoreTokenAsync(key, token, cancellationToken);
    }

    /// <inheritdoc />
    public async Task RemoveTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        await _tokenStore.RemoveTokenAsync(key, cancellationToken);
        _refreshCoordinator.ClearKey(key);
    }

    /// <inheritdoc />
    public async Task<string> RefreshTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        if (_refreshCoordinator.TryGetCachedFailure(key, out var cachedFailure))
        {
            throw cachedFailure;
        }

        var token = await _tokenStore.GetTokenAsync(key, cancellationToken);
        if (token is null)
        {
            throw new TokenNotFoundException($"No token found for client: {key}");
        }

        return await _refreshCoordinator.CoalesceRefreshAsync(
            key,
            RefreshCoalesceMode.Force,
            ct => ForceRefreshAsync(key, ct),
            cancellationToken);
    }

    /// <inheritdoc />
    public async Task<bool> HasTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        return await _tokenStore.HasTokenAsync(key, cancellationToken);
    }

    private async Task<string> RefreshIfNeededAsync(string key, CancellationToken cancellationToken)
    {
        var currentToken = await _tokenStore.GetTokenAsync(key, cancellationToken);
        if (currentToken is null)
        {
            throw new TokenNotFoundException($"No token found for client: {key}");
        }

        if (currentToken is { IsExpired: false, IsNearExpiration: false })
        {
            return currentToken.AccessToken;
        }

        return await RefreshTokenInternalAsync(key, currentToken, cancellationToken);
    }

    private async Task<string> ForceRefreshAsync(string key, CancellationToken cancellationToken)
    {
        var currentToken = await _tokenStore.GetTokenAsync(key, cancellationToken);
        if (currentToken is null)
        {
            throw new TokenNotFoundException($"No token found for client: {key}");
        }

        return await RefreshTokenInternalAsync(key, currentToken, cancellationToken);
    }

    private async Task<string> RefreshTokenInternalAsync(
        string clientId,
        OAuthToken currentToken,
        CancellationToken cancellationToken)
    {
        var storeGeneration = _refreshCoordinator.GetStoreGeneration(clientId);

        try
        {
            var refreshResponse = await _oauthService.RefreshTokenAsync(currentToken.RefreshToken, cancellationToken);
            var newToken = OAuthToken.FromRefreshTokenResponse(refreshResponse);

            if (_refreshCoordinator.GetStoreGeneration(clientId) != storeGeneration)
            {
                return await GetCurrentAccessTokenAsync(clientId, cancellationToken);
            }

            await _tokenStore.StoreTokenAsync(clientId, newToken, cancellationToken);
            return newToken.AccessToken;
        }
        catch (StravaHttpException ex) when (TokenRefreshCoordinator.IsTerminalRefreshFailure(ex))
        {
            if (_refreshCoordinator.GetStoreGeneration(clientId) == storeGeneration)
            {
                await _tokenStore.RemoveTokenAsync(clientId, cancellationToken);
            }

            _refreshCoordinator.ClearKey(clientId);

            var refreshException = new TokenRefreshException(
                $"Failed to refresh token for client {clientId}: {ex.Message}. The user must re-authorize their account.",
                ex);
            _refreshCoordinator.CacheFailure(clientId, refreshException);
            throw refreshException;
        }
        catch (StravaHttpException ex)
        {
            throw new TokenRefreshException($"Failed to refresh token for client {clientId}: {ex.Message}", ex);
        }
        catch (Exception ex) when (ex is not StravaException and not OperationCanceledException)
        {
            throw new TokenRefreshException($"Failed to refresh token for client: {clientId}", ex);
        }
    }

    private async Task<string> GetCurrentAccessTokenAsync(string clientId, CancellationToken cancellationToken)
    {
        var updatedToken = await _tokenStore.GetTokenAsync(clientId, cancellationToken);
        if (updatedToken is null)
        {
            throw new TokenNotFoundException($"No token found for client: {clientId}");
        }

        return updatedToken.AccessToken;
    }
}
