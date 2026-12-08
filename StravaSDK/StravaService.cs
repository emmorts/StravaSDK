using StravaSDK.Authentication;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK;

/// <summary>
/// Base class for Strava services that provides authentication and HTTP client access.
/// </summary>
/// <typeparam name="T">The concrete service type.</typeparam>
/// <param name="configuration">The client configuration used for requests and authentication.</param>
/// <param name="stravaHttpClient">The HTTP client used to send requests to the Strava API.</param>
public abstract class StravaService<T>(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : IStravaService<T>
    where T : StravaService<T>
{
    /// <summary>
    /// The client configuration used when building this service's requests and authentication.
    /// </summary>
    protected readonly IStravaConfiguration Configuration = configuration;

    /// <summary>
    /// The HTTP client used to send requests to the Strava API.
    /// </summary>
    protected readonly IStravaHttpClient HttpClient = stravaHttpClient;

    /// <summary>
    /// Configures this service to use the specified access token for subsequent requests.
    /// </summary>
    /// <param name="accessToken">The access token to use for authentication.</param>
    /// <returns>This service instance.</returns>
    public T WithAccessToken(string accessToken)
    {
        HttpClient.SetAccessToken(accessToken);
        return (T)this;
    }

    /// <summary>
    /// Configures this service to authenticate subsequent requests with the specified provider.
    /// </summary>
    /// <param name="authentication">The authentication provider.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>This service instance.</returns>
    public async Task<T> WithAuthenticationAsync(IAuthentication authentication, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(authentication);

        var accessToken = await authentication.GetAccessTokenAsync(cancellationToken);
        HttpClient.SetAccessToken(accessToken);
        return (T)this;
    }
}