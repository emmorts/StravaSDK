using StravaSDK.Clients;

namespace StravaSDK.Configuration;

/// <summary>
/// Default fluent builder that mutates a new instance of <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The configuration type to build; must have a public parameterless constructor.</typeparam>
public sealed class StravaClientConfigurationBuilder<T> : IStravaClientConfigurationBuilder<T> 
    where T : IStravaConfiguration
{
    private T _configuration = Activator.CreateInstance<T>();

    /// <inheritdoc />
    public StravaClientConfigurationBuilder<T> WithClientId(string clientId)
    {
        if (_configuration is IOAuth2Configuration oauth2Config)
        {
            oauth2Config.ClientId = clientId;
        }
        else
        {
            throw new InvalidOperationException("ClientId can only be set on configurations that support OAuth2");
        }

        return this;
    }
    
    /// <inheritdoc />
    public StravaClientConfigurationBuilder<T> WithClientSecret(string clientSecret)
    {
        if (_configuration is IOAuth2Configuration oauth2Config)
        {
            oauth2Config.ClientSecret = clientSecret;
        }
        else
        {
            throw new InvalidOperationException("ClientSecret can only be set on configurations that support OAuth2");
        }

        return this;
    }
    
    /// <inheritdoc />
    public StravaClientConfigurationBuilder<T> WithRedirectUri(string redirectUri)
    {
        _configuration.RedirectUri = redirectUri;

        return this;
    }
    
    /// <inheritdoc />
    public StravaClientConfigurationBuilder<T> WithAccessToken(string accessToken)
    {
        if (_configuration is ITokenConfiguration tokenConfig)
        {
            tokenConfig.AccessToken = accessToken;
        }
        else
        {
            throw new InvalidOperationException("AccessToken can only be set on configurations that support tokens");
        }

        return this;
    }
    
    /// <summary>
    /// Sets the client-side request limits enforced by the HTTP client.
    /// </summary>
    /// <param name="requestsPerFifteenMinutes">The maximum number of requests per 15-minute window.</param>
    /// <param name="requestsPerDay">The maximum number of requests per day.</param>
    /// <returns>This builder, for chaining.</returns>
    public StravaClientConfigurationBuilder<T> WithRateLimiter(int requestsPerFifteenMinutes, int requestsPerDay)
    {
        _configuration.RequestsPerFifteenMinutes = requestsPerFifteenMinutes;
        _configuration.RequestsPerDay = requestsPerDay;

        return this;
    }

    /// <summary>
    /// Configures the retry policy used by the resilience handler.
    /// </summary>
    /// <param name="maxRetryAttempts">The maximum number of retry attempts. Defaults to 3.</param>
    /// <param name="baseDelay">The base delay between retries. Defaults to 1 second.</param>
    /// <param name="maxDelay">The maximum delay between retries. Defaults to 30 seconds.</param>
    /// <param name="useJitter">Whether to add random jitter to retry delays. Defaults to <c>true</c>.</param>
    /// <returns>This builder, for chaining.</returns>
    public StravaClientConfigurationBuilder<T> WithRetryPolicy(
        int maxRetryAttempts = 3,
        TimeSpan? baseDelay = null,
        TimeSpan? maxDelay = null,
        bool useJitter = true)
    {
        _configuration.ResilienceOptions.MaxRetryAttempts = maxRetryAttempts;
        _configuration.ResilienceOptions.BaseDelay = baseDelay ?? TimeSpan.FromSeconds(1);
        _configuration.ResilienceOptions.MaxDelay = maxDelay ?? TimeSpan.FromSeconds(30);
        _configuration.ResilienceOptions.UseJitter = useJitter;

        return this;
    }

    /// <summary>
    /// Disables automatic retries by setting the maximum retry attempts to zero.
    /// </summary>
    /// <returns>This builder, for chaining.</returns>
    public StravaClientConfigurationBuilder<T> DisableRetries()
    {
        _configuration.ResilienceOptions.MaxRetryAttempts = 0;
        return this;
    }
    
    /// <inheritdoc />
    public T Build()
    {
        return _configuration;
    }
}