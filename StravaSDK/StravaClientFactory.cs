using Microsoft.Extensions.DependencyInjection;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK;

public class StravaClientFactory(IServiceProvider serviceProvider)
{
    public IStravaClient Create<TConfiguration>(Action<IStravaClientConfigurationBuilder<TConfiguration>> configure) 
        where TConfiguration : IStravaConfiguration
    {
        var builder = new StravaClientConfigurationBuilder<TConfiguration>();
        configure(builder);
        var configuration = builder.Build();
        var stravaHttpClient = serviceProvider.GetRequiredService<IStravaHttpClient>();
        
        return new StravaClient(configuration, stravaHttpClient);
    }
}