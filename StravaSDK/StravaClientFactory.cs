using Microsoft.Extensions.DependencyInjection;
using StravaSDK.Clients;
using StravaSDK.Configuration;

namespace StravaSDK;

public class StravaClientFactory
{
    private readonly IServiceProvider _serviceProvider;
    
    public StravaClientFactory(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }
    
    public IStravaClient Create<TConfiguration>(Action<IStravaClientConfigurationBuilder<TConfiguration>> configure) 
        where TConfiguration : IStravaConfiguration
    {
        var builder = new StravaClientConfigurationBuilder<TConfiguration>();
        configure(builder);
        var configuration = builder.Build();
        var stravaHttpClient = _serviceProvider.GetRequiredService<IStravaHttpClient>();
        
        return new StravaClient(configuration, stravaHttpClient);
    }
}