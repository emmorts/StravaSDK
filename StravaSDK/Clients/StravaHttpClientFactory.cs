using Microsoft.Extensions.Logging;
using StravaSDK.Configuration;
using StravaSDK.TokenManagement;

namespace StravaSDK.Clients;

internal static class StravaHttpClientFactory
{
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
