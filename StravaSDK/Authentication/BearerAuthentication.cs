namespace StravaSDK.Authentication;

public class BearerAuthentication : IAuthentication
{
    public string AccessToken { get; }

    public BearerAuthentication(string accessToken)
    {
        AccessToken = accessToken;
    }
}