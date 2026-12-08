namespace StravaSDK.Configuration;

/// <summary>
/// Fluent builder for Strava client configurations.
/// </summary>
/// <typeparam name="T">The configuration type produced by <see cref="Build"/>.</typeparam>
public interface IStravaClientConfigurationBuilder<T> where T : IStravaConfiguration
{
    /// <summary>
    /// Sets the OAuth2 client identifier.
    /// </summary>
    /// <param name="clientId">The OAuth2 client identifier.</param>
    /// <returns>This builder, for chaining.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <typeparamref name="T"/> does not implement <see cref="IOAuth2Configuration"/>.</exception>
    StravaClientConfigurationBuilder<T> WithClientId(string clientId);

    /// <summary>
    /// Sets the OAuth2 client secret.
    /// </summary>
    /// <param name="clientSecret">The OAuth2 client secret.</param>
    /// <returns>This builder, for chaining.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <typeparamref name="T"/> does not implement <see cref="IOAuth2Configuration"/>.</exception>
    StravaClientConfigurationBuilder<T> WithClientSecret(string clientSecret);

    /// <summary>
    /// Sets the redirect URI used by the OAuth2 authorization flow.
    /// </summary>
    /// <param name="redirectUri">The redirect URI.</param>
    /// <returns>This builder, for chaining.</returns>
    StravaClientConfigurationBuilder<T> WithRedirectUri(string redirectUri);

    /// <summary>
    /// Sets the access token used directly for requests.
    /// </summary>
    /// <param name="accessToken">The access token.</param>
    /// <returns>This builder, for chaining.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <typeparamref name="T"/> does not implement <see cref="ITokenConfiguration"/>.</exception>
    StravaClientConfigurationBuilder<T> WithAccessToken(string accessToken);

    /// <summary>
    /// Creates the configured instance.
    /// </summary>
    /// <returns>The configuration instance.</returns>
    T Build();
}