using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StravaSDK.Configuration;

namespace StravaSDK.Tests.Integration;

[SetUpFixture]
public class IntegrationTestBase
{
    private IServiceProvider _serviceProvider = null!;
    
    [OneTimeSetUp]
    public void GlobalSetup()
    {
        _serviceProvider = GetServiceProvider();
    }

    [OneTimeTearDown]
    public void GlobalCleanup()
    {
    }

    protected static CancellationToken GetCancellationToken()
    {
        return CancellationToken.None;
    }

    protected IStravaClient GetClient()
    {
        var currentDirectory = Directory.GetCurrentDirectory();
        var libraryRootDirectory = Path.GetFullPath(Path.Combine(currentDirectory, @"..\..\..\"));
        
        var configuration = new ConfigurationBuilder()
            .SetBasePath(libraryRootDirectory)
            .AddJsonFile("appsettings.json")
            .Build();
        
        var stravaOptions = configuration.GetSection(StravaOptions.Path).Get<StravaOptions>();
        
        var clientFactory = _serviceProvider.GetRequiredService<StravaClientFactory>();
        
        return clientFactory.Create<StravaClientConfiguration>(c => c
            .WithClientId(stravaOptions.ClientId)
            .WithClientSecret(stravaOptions.ClientSecret)
            .WithAccessToken(stravaOptions.AccessToken)
        );
    }

    private static IServiceProvider GetServiceProvider()
    {
        var serviceCollection = new ServiceCollection();
        
        serviceCollection.AddStravaSDK();
        
        return serviceCollection.BuildServiceProvider();
    }
}