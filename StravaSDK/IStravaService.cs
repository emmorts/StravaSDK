using StravaSDK.Authentication;

namespace StravaSDK;

/// <summary>
/// Base interface for Strava services.
/// </summary>
/// <typeparam name="T">The concrete service type.</typeparam>
public interface IStravaService<T>
{
    /// <summary>
    /// Configures this service to use the specified access token for subsequent requests.
    /// </summary>
    /// <param name="accessToken">The access token to use for authentication.</param>
    /// <returns>This service instance.</returns>
    T WithAccessToken(string accessToken);

    /// <summary>
    /// Configures this service to authenticate subsequent requests with the specified provider.
    /// </summary>
    /// <param name="authentication">The authentication provider.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>This service instance.</returns>
    Task<T> WithAuthenticationAsync(IAuthentication authentication, CancellationToken cancellationToken = default);
}