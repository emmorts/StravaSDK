using StravaSDK.Configuration;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Keeps managed client configuration in sync with the authoritative token store.
/// </summary>
internal static class TokenConfigSynchronizer
{
    public static async Task SyncFromStoreAsync(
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

        var token = await tokenStore.GetTokenAsync(configuration.ClientId, cancellationToken);
        if (token is null)
        {
            return;
        }

        configuration.AccessToken = token.AccessToken;
        configuration.RefreshToken = token.RefreshToken;
        configuration.ExpiresAt = token.ExpiresAt;
    }
}
