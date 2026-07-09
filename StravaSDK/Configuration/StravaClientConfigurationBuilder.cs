using StravaSDK.Clients;

namespace StravaSDK.Configuration;

public sealed class StravaClientConfigurationBuilder<T> : IStravaClientConfigurationBuilder<T> 
    where T : IStravaConfiguration
{
    private T _configuration = Activator.CreateInstance<T>();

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
    
    public StravaClientConfigurationBuilder<T> WithRedirectUri(string redirectUri)
    {
        _configuration.RedirectUri = redirectUri;

        return this;
    }
    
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
    
    public StravaClientConfigurationBuilder<T> WithRateLimiter(int requestsPerFifteenMinutes, int requestsPerDay)
    {
        _configuration.RequestsPerFifteenMinutes = requestsPerFifteenMinutes;
        _configuration.RequestsPerDay = requestsPerDay;

        return this;
    }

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

    public StravaClientConfigurationBuilder<T> DisableRetries()
    {
        _configuration.ResilienceOptions.MaxRetryAttempts = 0;
        return this;
    }
    
    public T Build()
    {
        return _configuration;
    }
}