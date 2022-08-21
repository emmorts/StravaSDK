using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK;

public abstract class StravaService<T> : IStravaService<T>
    where T : StravaService<T>
{
    protected readonly IStravaConfiguration Configuration;
    protected readonly IStravaHttpClient HttpClient;
    
    protected StravaService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    {
        Configuration = configuration;
        HttpClient = stravaHttpClient;
    }

    public T WithAccessToken(string accessToken)
    {
        HttpClient.SetAccessToken(accessToken);

        return (T)this;
    }
}