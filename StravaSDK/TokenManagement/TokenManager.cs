using System.Collections.Concurrent;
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
    public async Task<string> GetValidAccessTokenAsync(string userId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(userId);

        var token = await _tokenStore.GetTokenAsync(userId, cancellationToken);
        if (token is null)
        {
            throw new TokenNotFoundException($"No token found for user: {userId}");
        }

        if (!token.IsExpired && !token.IsNearExpiration)
        {
            return token.AccessToken;
        }

        var semaphore = _refreshSemaphores.GetOrAdd(userId, _ => new SemaphoreSlim(1, 1));
        await semaphore.WaitAsync(cancellationToken);

        try
        {
            var currentToken = await _tokenStore.GetTokenAsync(userId, cancellationToken);
            if (currentToken is null)
            {
                throw new TokenNotFoundException($"No token found for user: {userId}");
            }

            if (!currentToken.IsExpired && !currentToken.IsNearExpiration)
            {
                return currentToken.AccessToken;
            }

            return await RefreshTokenInternalAsync(userId, currentToken, cancellationToken);
        }
        finally
        {
            semaphore.Release();
        }
    }

    /// <inheritdoc />
    public async Task StoreTokenAsync(string userId, OAuthToken token, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(userId);
        ArgumentNullException.ThrowIfNull(token);

        await _tokenStore.StoreTokenAsync(userId, token, cancellationToken);
    }

    /// <inheritdoc />
    public async Task RemoveTokenAsync(string userId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(userId);

        await _tokenStore.RemoveTokenAsync(userId, cancellationToken);
        
        if (_refreshSemaphores.TryRemove(userId, out var semaphore))
        {
            semaphore.Dispose();
        }
    }

    /// <inheritdoc />
    public async Task<string> RefreshTokenAsync(string userId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(userId);

        var token = await _tokenStore.GetTokenAsync(userId, cancellationToken);
        if (token is null)
        {
            throw new TokenNotFoundException($"No token found for user: {userId}");
        }

        var semaphore = _refreshSemaphores.GetOrAdd(userId, _ => new SemaphoreSlim(1, 1));
        await semaphore.WaitAsync(cancellationToken);

        try
        {
            var currentToken = await _tokenStore.GetTokenAsync(userId, cancellationToken);
            if (currentToken is null)
            {
                throw new TokenNotFoundException($"No token found for user: {userId}");
            }

            return await RefreshTokenInternalAsync(userId, currentToken, cancellationToken);
        }
        finally
        {
            semaphore.Release();
        }
    }

    private async Task<string> RefreshTokenInternalAsync(string userId, OAuthToken currentToken, CancellationToken cancellationToken)
    {
        try
        {
            var refreshResponse = await _oauthService.RefreshTokenAsync(currentToken.RefreshToken, cancellationToken);
            var newToken = OAuthToken.FromRefreshTokenResponse(refreshResponse);
            
            await _tokenStore.StoreTokenAsync(userId, newToken, cancellationToken);
            return newToken.AccessToken;
        }
        catch (Exception ex)
        {
            throw new TokenRefreshException($"Failed to refresh token for user: {userId}", ex);
        }
    }
}