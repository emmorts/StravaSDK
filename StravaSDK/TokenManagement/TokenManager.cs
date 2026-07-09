using System.Collections.Concurrent;
using StravaSDK.Clients.Exceptions;
using StravaSDK.OAuth;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Default implementation of ITokenManager that handles token storage and automatic refresh.
/// </summary>
public sealed class TokenManager : ITokenManager
{
    private readonly ITokenStore _tokenStore;
    private readonly IOAuthService _oauthService;
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _refreshSemaphores = new();

    /// <summary>
    /// Initializes a new instance of the TokenManager class.
    /// </summary>
    /// <param name="tokenStore">The token store implementation.</param>
    /// <param name="oauthService">The OAuth service for token refresh operations.</param>
    public TokenManager(ITokenStore tokenStore, IOAuthService oauthService)
    {
        _tokenStore = tokenStore ?? throw new ArgumentNullException(nameof(tokenStore));
        _oauthService = oauthService ?? throw new ArgumentNullException(nameof(oauthService));
    }

    /// <inheritdoc />
    public async Task<string> GetValidAccessTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        var token = await _tokenStore.GetTokenAsync(key, cancellationToken);
        if (token is null)
        {
            throw new TokenNotFoundException($"No token found for client: {key}");
        }

        if (token is { IsExpired: false, IsNearExpiration: false })
        {
            return token.AccessToken;
        }

        var semaphore = _refreshSemaphores.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
        await semaphore.WaitAsync(cancellationToken);

        try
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
        finally
        {
            semaphore.Release();
        }
    }

    /// <inheritdoc />
    public async Task StoreTokenAsync(string key, OAuthToken token, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);
        ArgumentNullException.ThrowIfNull(token);

        await _tokenStore.StoreTokenAsync(key, token, cancellationToken);
    }

    /// <inheritdoc />
    public async Task RemoveTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        await _tokenStore.RemoveTokenAsync(key, cancellationToken);
        
        if (_refreshSemaphores.TryRemove(key, out var semaphore))
        {
            semaphore.Dispose();
        }
    }

    /// <inheritdoc />
    public async Task<string> RefreshTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        var token = await _tokenStore.GetTokenAsync(key, cancellationToken);
        if (token is null)
        {
            throw new TokenNotFoundException($"No token found for client: {key}");
        }

        var semaphore = _refreshSemaphores.GetOrAdd(key, _ => new SemaphoreSlim(1, 1));
        await semaphore.WaitAsync(cancellationToken);

        try
        {
            var currentToken = await _tokenStore.GetTokenAsync(key, cancellationToken);
            if (currentToken is null)
            {
                throw new TokenNotFoundException($"No token found for client: {key}");
            }

            return await RefreshTokenInternalAsync(key, currentToken, cancellationToken);
        }
        finally
        {
            semaphore.Release();
        }
    }

    /// <inheritdoc />
    public async Task<bool> HasTokenAsync(string key, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(key);

        return await _tokenStore.HasTokenAsync(key, cancellationToken);
    }

    private async Task<string> RefreshTokenInternalAsync(string clientId, OAuthToken currentToken, CancellationToken cancellationToken)
    {
        try
        {
            var refreshResponse = await _oauthService.RefreshTokenAsync(currentToken.RefreshToken, cancellationToken);
            var newToken = OAuthToken.FromRefreshTokenResponse(refreshResponse);
            
            await _tokenStore.StoreTokenAsync(clientId, newToken, cancellationToken);
            return newToken.AccessToken;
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
}