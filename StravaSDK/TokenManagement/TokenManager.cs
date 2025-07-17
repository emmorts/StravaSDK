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
    public async Task<string> GetValidAccessTokenAsync(string clientId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(clientId);

        var token = await _tokenStore.GetTokenAsync(clientId, cancellationToken);
        if (token is null)
        {
            throw new TokenNotFoundException($"No token found for client: {clientId}");
        }

        if (token is { IsExpired: false, IsNearExpiration: false })
        {
            return token.AccessToken;
        }

        var semaphore = _refreshSemaphores.GetOrAdd(clientId, _ => new SemaphoreSlim(1, 1));
        await semaphore.WaitAsync(cancellationToken);

        try
        {
            var currentToken = await _tokenStore.GetTokenAsync(clientId, cancellationToken);
            if (currentToken is null)
            {
                throw new TokenNotFoundException($"No token found for client: {clientId}");
            }

            if (currentToken is { IsExpired: false, IsNearExpiration: false })
            {
                return currentToken.AccessToken;
            }

            return await RefreshTokenInternalAsync(clientId, currentToken, cancellationToken);
        }
        finally
        {
            semaphore.Release();
        }
    }

    /// <inheritdoc />
    public async Task StoreTokenAsync(string clientId, OAuthToken token, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(clientId);
        ArgumentNullException.ThrowIfNull(token);

        await _tokenStore.StoreTokenAsync(clientId, token, cancellationToken);
    }

    /// <inheritdoc />
    public async Task RemoveTokenAsync(string clientId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(clientId);

        await _tokenStore.RemoveTokenAsync(clientId, cancellationToken);
        
        if (_refreshSemaphores.TryRemove(clientId, out var semaphore))
        {
            semaphore.Dispose();
        }
    }

    /// <inheritdoc />
    public async Task<string> RefreshTokenAsync(string clientId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(clientId);

        var token = await _tokenStore.GetTokenAsync(clientId, cancellationToken);
        if (token is null)
        {
            throw new TokenNotFoundException($"No token found for client: {clientId}");
        }

        var semaphore = _refreshSemaphores.GetOrAdd(clientId, _ => new SemaphoreSlim(1, 1));
        await semaphore.WaitAsync(cancellationToken);

        try
        {
            var currentToken = await _tokenStore.GetTokenAsync(clientId, cancellationToken);
            if (currentToken is null)
            {
                throw new TokenNotFoundException($"No token found for client: {clientId}");
            }

            return await RefreshTokenInternalAsync(clientId, currentToken, cancellationToken);
        }
        finally
        {
            semaphore.Release();
        }
    }

    /// <inheritdoc />
    public async Task<bool> HasTokenAsync(string clientId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(clientId);

        return await _tokenStore.HasTokenAsync(clientId, cancellationToken);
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
        catch (Exception ex)
        {
            throw new TokenRefreshException($"Failed to refresh token for client: {clientId}", ex);
        }
    }
}