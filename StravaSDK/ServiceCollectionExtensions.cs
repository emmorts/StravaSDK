using Microsoft.Extensions.DependencyInjection;
using StravaSDK.Clients;

namespace StravaSDK;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddStravaSDK(this IServiceCollection services)
    {
        services.AddHttpClient<IStravaHttpClient, StravaHttpClient>();
        
        services.AddScoped<StravaClientFactory>();
        
        return services;
    }
}