using StravaSDK.Configuration;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Seeds the token store from managed client configuration when refresh credentials are provided.
/// </summary>
internal static class TokenStoreSeeder
{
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

        if (await tokenStore.HasTokenAsync(configuration.ClientId, cancellationToken))
        {
            return;
        }

        if (string.IsNullOrEmpty(configuration.AccessToken) ||
            string.IsNullOrEmpty(configuration.RefreshToken))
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
