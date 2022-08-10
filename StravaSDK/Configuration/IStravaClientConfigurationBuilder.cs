namespace StravaSDK.Configuration;

public interface IStravaClientConfigurationBuilder<T> where T : IStravaConfiguration
{
    StravaClientConfigurationBuilder<T> WithClientId(string clientId);
    StravaClientConfigurationBuilder<T> WithClientSecret(string clientSecret);
    StravaClientConfigurationBuilder<T> WithRedirectUri(string redirectUri);
    StravaClientConfigurationBuilder<T> WithAccessToken(string accessToken);
    T Build();
}