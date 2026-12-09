namespace StravaSDK.TokenManagement;

/// <summary>
/// Seeds the token store from client options when refresh credentials are provided.
/// </summary>
internal static class TokenStoreSeeder
{
    /// <summary>
    /// Seeds the token store from <paramref name="options"/> when its access and refresh tokens
    /// are set and the store has no token for the effective default token key yet.
    /// </summary>
    /// <param name="options">The client options providing the initial token.</param>
    /// <param name="tokenStore">The token store to seed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="options"/> or <paramref name="tokenStore"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when a refresh token is configured without <see cref="StravaClientOptions.ClientId"/>
    /// and <see cref="StravaClientOptions.ClientSecret"/>.
    /// </exception>
    public static async Task EnsureSeededAsync(
        StravaClientOptions options,
        ITokenStore tokenStore,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(tokenStore);

        if (string.IsNullOrEmpty(options.AccessToken) ||
            string.IsNullOrEmpty(options.RefreshToken))
        {
            return;
        }

        if (!options.HasOAuthCredentials)
        {
            throw new InvalidOperationException(
                "Token refresh requires ClientId, ClientSecret, AccessToken, and RefreshToken to be configured.");
        }

        var tokenKey = options.EffectiveDefaultTokenKey;
        if (string.IsNullOrWhiteSpace(tokenKey))
        {
            return;
        }

        if (await tokenStore.HasTokenAsync(tokenKey, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        var token = OAuthToken.FromConfiguration(
            options.AccessToken,
            options.RefreshToken,
            options.ExpiresAt ?? DateTimeOffset.UnixEpoch);

        await tokenStore.StoreTokenAsync(tokenKey, token, cancellationToken).ConfigureAwait(false);
    }
}
