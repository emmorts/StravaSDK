using System.Reflection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StravaSDK.Configuration;

namespace StravaSDK.Tests;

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
        var libraryRootDirectory = GetExecutingAssemblyRootLocation();
        
        var configuration = new ConfigurationBuilder()
            .SetBasePath(libraryRootDirectory)
            .AddJsonFile("appsettings.json")
            .Build();
        
        var stravaOptions = configuration.GetSection(StravaOptions.Path).Get<StravaOptions>();
        if (stravaOptions == null)
        {
            throw new ArgumentNullException(nameof(stravaOptions), "Strava options must be provided");
        }
        
        var clientFactory = _serviceProvider.GetRequiredService<StravaClientFactory>();
        
        return clientFactory.Create<StravaClientConfiguration>(c => c
            .WithClientId(stravaOptions.ClientId)
            .WithClientSecret(stravaOptions.ClientSecret)
            .WithAccessToken(stravaOptions.AccessToken)
            .WithRateLimiter(100, 1000)
        );
    }

    private static string GetExecutingAssemblyRootLocation()
    {
        var currentDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        if (string.IsNullOrEmpty(currentDirectory))
        {
            throw new ArgumentNullException(nameof(currentDirectory));
        }
        
        var executingAssemblyRoot = Path.Combine(currentDirectory, @"..\..\..\");

        return executingAssemblyRoot
            .Replace('\\', Path.DirectorySeparatorChar)
            .Replace('/', Path.DirectorySeparatorChar);
    }

    private static IServiceProvider GetServiceProvider()
    {
        var serviceCollection = new ServiceCollection();
        
        serviceCollection.AddStravaSDK();
        
        return serviceCollection.BuildServiceProvider();
    }
}