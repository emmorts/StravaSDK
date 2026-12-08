using StravaSDK.Configuration;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Seeds the token store from managed client configuration when refresh credentials are provided.
/// </summary>
internal static class TokenStoreSeeder
{
    /// <summary>
    /// Seeds the token store from the managed client configuration when its access and refresh tokens
    /// are set and the store has no token for the client id yet.
    /// </summary>
    /// <param name="configuration">The managed client configuration providing the initial token.</param>
    /// <param name="tokenStore">The token store to seed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="configuration"/> or <paramref name="tokenStore"/> is null.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when a refresh token is configured without a client secret, which token refresh requires.
    /// </exception>
    /// <remarks>
    /// A configuration without a client id, access token, or refresh token is left untouched.
    /// </remarks>
    public static async Task EnsureSeededAsync(
        ManagedStravaClientConfiguration configuration,
        ITokenStore tokenStore,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(tokenStore);

        if (string.IsNullOrEmpty(configuration.ClientId))
        {
            return;
        }

        if (string.IsNullOrEmpty(configuration.AccessToken) ||
            string.IsNullOrEmpty(configuration.RefreshToken))
        {
            return;
        }

        if (await tokenStore.HasTokenAsync(configuration.ClientId, cancellationToken))
        {
            return;
        }

        if (string.IsNullOrEmpty(configuration.ClientSecret))
        {
            throw new InvalidOperationException(
                "Token refresh requires ClientId, ClientSecret, AccessToken, and RefreshToken to be configured.");
        }

        var token = OAuthToken.FromConfiguration(
            configuration.AccessToken,
            configuration.RefreshToken,
            ResolveExpiresAt(configuration));

        await tokenStore.StoreTokenAsync(configuration.ClientId, token, cancellationToken);
    }

    private static long ResolveExpiresAt(ManagedStravaClientConfiguration configuration) =>
        configuration.ExpiresAt ?? 0;
}
