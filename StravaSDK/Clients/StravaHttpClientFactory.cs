using Microsoft.Extensions.Logging;
using StravaSDK.Configuration;
using StravaSDK.TokenManagement;

namespace StravaSDK.Clients;

/// <summary>
/// Creates fully configured <see cref="StravaHttpClient"/> instances.
/// </summary>
internal static class StravaHttpClientFactory
{
    /// <summary>
    /// Creates a <see cref="StravaHttpClient"/> and applies rate limiting when both the
    /// fifteen-minute and daily request limits are configured.
    /// </summary>
    /// <param name="httpClient">The HTTP client used to send requests.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="tokenManager">Optional token manager for OAuth2 token management.</param>
    /// <param name="tokenStore">Optional token store kept in sync with the token manager.</param>
    /// <param name="configuration">The client configuration supplying the API base URL and rate limits.</param>
    /// <returns>The configured HTTP client.</returns>
    internal static StravaHttpClient Create(
        HttpClient httpClient,
        ILogger<StravaHttpClient> logger,
        ITokenManager? tokenManager,
        ITokenStore? tokenStore,
        IStravaConfiguration configuration)
    {
        var client = new StravaHttpClient(httpClient, logger, tokenManager, tokenStore, configuration);

        if (configuration.RequestsPerFifteenMinutes is int shortTerm &&
            configuration.RequestsPerDay is int longTerm)
        {
            client.AddRateLimiter(shortTerm, longTerm);
        }

        return client;
    }
}
