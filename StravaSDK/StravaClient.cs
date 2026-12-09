using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using StravaSDK.Activities;
using StravaSDK.Athletes;
using StravaSDK.Clients;
using StravaSDK.Clubs;
using StravaSDK.Gear;
using StravaSDK.OAuth;
using StravaSDK.Routes;
using StravaSDK.Segments;
using StravaSDK.Subscriptions;
using StravaSDK.TokenManagement;
using StravaSDK.Uploads;

namespace StravaSDK;

/// <summary>
/// Default implementation of <see cref="IStravaClient"/> supporting both standalone instantiation
/// and dependency-injection registration.
/// </summary>
public sealed class StravaClient : IStravaClient
{
    private readonly StravaHttpClient _httpClient;
    private readonly OAuthService _oAuthService;

    /// <summary>
    /// Initializes a new standalone <see cref="StravaClient"/> configured with a static access token.
    /// </summary>
    /// <param name="accessToken">The Strava OAuth access token.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="accessToken"/> is <see langword="null"/>, empty, or whitespace.</exception>
    public StravaClient(string accessToken)
        : this(CreateTokenOptions(accessToken))
    {
    }

    /// <summary>
    /// Initializes a new standalone <see cref="StravaClient"/> from the specified options.
    /// </summary>
    /// <param name="options">The client configuration options.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="options"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Thrown when <see cref="StravaClientOptions.ApiBaseUrl"/> is invalid.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when enabled rate-limit values are not positive.</exception>
    public StravaClient(StravaClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        var snapshot = options.Clone();
        snapshot.Validate();

        var loggerFactory = snapshot.LoggerFactory ?? NullLoggerFactory.Instance;
        var rateLimitState = new RateLimitState();

        HttpClient httpClient;
        bool ownsHttpClient;
        if (snapshot.HttpClient is not null)
        {
            httpClient = snapshot.HttpClient;
            ownsHttpClient = false;
        }
        else
        {
            var socketsHandler = new SocketsHttpHandler
            {
                PooledConnectionLifetime = TimeSpan.FromMinutes(2)
            };
            var resilienceHandler = new StravaResilienceHandler(
                loggerFactory.CreateLogger<StravaResilienceHandler>(),
                snapshot.Resilience,
                rateLimitState)
            {
                InnerHandler = socketsHandler
            };

            httpClient = new HttpClient(resilienceHandler, disposeHandler: true);
            ownsHttpClient = true;
        }

        var authClient = new AuthenticationApiClient(
            () => httpClient,
            loggerFactory.CreateLogger<AuthenticationApiClient>(),
            snapshot);

        var tokenStore = snapshot.TokenStore ?? new MemoryTokenStore();
        var coordinator = new TokenRefreshCoordinator();
        var internalOAuth = new OAuthService(snapshot, authClient);
        var tokenManager = new TokenManager(tokenStore, internalOAuth, coordinator);
        var publicOAuth = new OAuthService(snapshot, authClient, tokenManager, snapshot.EffectiveDefaultTokenKey);

        var stravaHttpClient = new StravaHttpClient(
            () => httpClient,
            ownsHttpClient,
            ownsHttpClient ? httpClient : null,
            loggerFactory.CreateLogger<StravaHttpClient>(),
            tokenManager,
            tokenStore,
            snapshot,
            rateLimitState);

        _httpClient = stravaHttpClient;
        _oAuthService = publicOAuth;

        Activities = new ActivityService(stravaHttpClient);
        Athletes = new AthleteService(stravaHttpClient);
        Clubs = new ClubService(stravaHttpClient);
        Gear = new GearService(stravaHttpClient);
        OAuth = publicOAuth;
        Routes = new RouteService(stravaHttpClient);
        Segments = new SegmentService(stravaHttpClient);
        SegmentEfforts = new SegmentEffortService(stravaHttpClient);
        Subscriptions = new SubscriptionService(snapshot, authClient);
        Uploads = new UploadService(stravaHttpClient);
        Tokens = tokenManager;
        RateLimits = rateLimitState;
    }

    internal StravaClient(
        StravaHttpClient httpClient,
        OAuthService oAuthService,
        ISubscriptionService subscriptions,
        ITokenManager tokens,
        RateLimitState rateLimits)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _oAuthService = oAuthService ?? throw new ArgumentNullException(nameof(oAuthService));

        Activities = new ActivityService(httpClient);
        Athletes = new AthleteService(httpClient);
        Clubs = new ClubService(httpClient);
        Gear = new GearService(httpClient);
        OAuth = oAuthService;
        Routes = new RouteService(httpClient);
        Segments = new SegmentService(httpClient);
        SegmentEfforts = new SegmentEffortService(httpClient);
        Subscriptions = subscriptions ?? throw new ArgumentNullException(nameof(subscriptions));
        Uploads = new UploadService(httpClient);
        Tokens = tokens ?? throw new ArgumentNullException(nameof(tokens));
        RateLimits = rateLimits ?? throw new ArgumentNullException(nameof(rateLimits));
    }

    /// <inheritdoc />
    public IActivityService Activities { get; }

    /// <inheritdoc />
    public IAthleteService Athletes { get; }

    /// <inheritdoc />
    public IClubService Clubs { get; }

    /// <inheritdoc />
    public IGearService Gear { get; }

    /// <inheritdoc />
    public IOAuthService OAuth { get; }

    /// <inheritdoc />
    public IRouteService Routes { get; }

    /// <inheritdoc />
    public ISegmentService Segments { get; }

    /// <inheritdoc />
    public ISegmentEffortService SegmentEfforts { get; }

    /// <inheritdoc />
    public ISubscriptionService Subscriptions { get; }

    /// <inheritdoc />
    public IUploadService Uploads { get; }

    /// <inheritdoc />
    public ITokenManager Tokens { get; }

    /// <inheritdoc />
    public RateLimitState RateLimits { get; }

    /// <inheritdoc />
    public IStravaClient WithAccessToken(string accessToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);
        var derivedHttp = _httpClient.WithAuthContext(new StravaAuthContext(ExplicitAccessToken: accessToken));
        return new StravaClient(derivedHttp, _oAuthService, Subscriptions, Tokens, RateLimits);
    }

    /// <inheritdoc />
    public IStravaClient WithTokenKey(string tokenKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tokenKey);
        var derivedHttp = _httpClient.WithAuthContext(new StravaAuthContext(TokenKey: tokenKey));
        var derivedOAuth = _oAuthService.WithDefaultTokenKey(tokenKey);
        return new StravaClient(derivedHttp, derivedOAuth, Subscriptions, Tokens, RateLimits);
    }

    /// <inheritdoc />
    public void Dispose() => _httpClient.Dispose();

    /// <inheritdoc />
    public ValueTask DisposeAsync() => _httpClient.DisposeAsync();

    private static StravaClientOptions CreateTokenOptions(string accessToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accessToken);
        return new StravaClientOptions { AccessToken = accessToken };
    }
}
