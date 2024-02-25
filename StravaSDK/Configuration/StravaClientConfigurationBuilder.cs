namespace StravaSDK.Configuration;

public sealed class StravaClientConfigurationBuilder<T> : IStravaClientConfigurationBuilder<T> 
    where T : IStravaConfiguration
{
    private T _configuration = Activator.CreateInstance<T>();

    public StravaClientConfigurationBuilder<T> WithClientId(string clientId)
    {
        _configuration.ClientId = clientId;

        return this;
    }
    
    public StravaClientConfigurationBuilder<T> WithClientSecret(string clientSecret)
    {
        _configuration.ClientSecret = clientSecret;

        return this;
    }
    
    public StravaClientConfigurationBuilder<T> WithRedirectUri(string redirectUri)
    {
        _configuration.RedirectUri = redirectUri;

        return this;
    }
    
    public StravaClientConfigurationBuilder<T> WithAccessToken(string accessToken)
    {
        _configuration.AccessToken = accessToken;

        return this;
    }
    
    public StravaClientConfigurationBuilder<T> WithRateLimiter(int requestsPerFifteenMinutes, int requestsPerDay)
    {
        _configuration.RequestsPerFifteenMinutes = requestsPerFifteenMinutes;
        _configuration.RequestsPerDay = requestsPerDay;

        return this;
    }
    
    public T Build()
    {
        return _configuration;
    }
}