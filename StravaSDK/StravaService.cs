using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK;

public abstract class StravaService<T>(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : IStravaService<T>
    where T : StravaService<T>
{
    protected readonly IStravaConfiguration Configuration = configuration;
    protected readonly IStravaHttpClient HttpClient = stravaHttpClient;

    public T WithAccessToken(string accessToken)
    {
        HttpClient.SetAccessToken(accessToken);

        return (T)this;
    }
}