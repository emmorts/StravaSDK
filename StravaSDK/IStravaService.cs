using StravaSDK.Authentication;

namespace StravaSDK;

/// <summary>
/// Base interface for Strava services.
/// </summary>
/// <typeparam name="T">The concrete service type.</typeparam>
public interface IStravaService<T>
{
    /// <summary>
    /// Creates a new instance of the service with the specified access token.
    /// </summary>
    /// <param name="accessToken">The access token to use for authentication.</param>
    /// <returns>A new instance of the service configured with the access token.</returns>
    T WithAccessToken(string accessToken);

    /// <summary>
    /// Creates a new instance of the service with the specified authentication provider.
    /// </summary>
    /// <param name="authentication">The authentication provider.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A new instance of the service configured with the authentication provider.</returns>
    Task<T> WithAuthenticationAsync(IAuthentication authentication, CancellationToken cancellationToken = default);
}