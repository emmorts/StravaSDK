namespace StravaSDK;

public interface IStravaService<T>
{
    T WithAccessToken(string accessToken);
}