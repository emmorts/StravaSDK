using StravaSDK.Authentication;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK;

/// <summary>
/// Base class for Strava services that provides authentication and HTTP client access.
/// </summary>
/// <typeparam name="T">The concrete service type.</typeparam>
public abstract class StravaService<T>(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : IStravaService<T>
    where T : StravaService<T>
{
    protected readonly IStravaConfiguration Configuration = configuration;
    protected readonly IStravaHttpClient HttpClient = stravaHttpClient;

    /// <summary>
    /// Creates a new instance of the service with the specified access token.
    /// </summary>
    /// <param name="accessToken">The access token to use for authentication.</param>
    /// <returns>A new instance of the service configured with the access token.</returns>
    public T WithAccessToken(string accessToken)
    {
        HttpClient.SetAccessToken(accessToken);
        return (T)this;
    }

    /// <summary>
    /// Creates a new instance of the service with the specified authentication provider.
    /// </summary>
    /// <param name="authentication">The authentication provider.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A new instance of the service configured with the authentication provider.</returns>
    public async Task<T> WithAuthenticationAsync(IAuthentication authentication, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(authentication);

        var accessToken = await authentication.GetAccessTokenAsync(cancellationToken);
        HttpClient.SetAccessToken(accessToken);
        return (T)this;
    }
}