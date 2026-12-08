using StravaSDK.Configuration;

namespace StravaSDK.TokenManagement;

/// <summary>
/// Keeps managed client configuration in sync with the authoritative token store.
/// </summary>
internal static class TokenConfigSynchronizer
{
    /// <summary>
    /// Copies the stored token for the configured client id into the managed client configuration.
    /// </summary>
    /// <param name="configuration">The managed client configuration to update.</param>
    /// <param name="tokenStore">The authoritative token store.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="configuration"/> or <paramref name="tokenStore"/> is null.
    /// </exception>
    /// <remarks>
    /// Does nothing when the configuration has no client id or the store has no token for it.
    /// </remarks>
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
