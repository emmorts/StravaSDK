using Microsoft.Extensions.Logging;
using StravaSDK.Clients;
using StravaSDK.TokenManagement;

namespace StravaSDK;

/// <summary>
/// Unified configuration options for <see cref="StravaClient"/> and dependency-injection registration.
/// </summary>
public sealed class StravaClientOptions
{
    /// <summary>
    /// The default Strava v3 API base URL.
    /// </summary>
    public const string DefaultApiBaseUrl = "https://www.strava.com/api/v3/";

    /// <summary>
    /// Gets or sets a static or initial access token for Strava API requests.
    /// </summary>
    public string? AccessToken { get; set; }

    /// <summary>
    /// Gets or sets a refresh token used for automatic token refresh when OAuth credentials are configured.
    /// </summary>
    public string? RefreshToken { get; set; }

    /// <summary>
    /// Gets or sets the UTC expiration timestamp of <see cref="AccessToken"/> when seeding a managed token store.
    /// </summary>
    public DateTimeOffset? ExpiresAt { get; set; }

    /// <summary>
    /// Gets or sets the OAuth2 client identifier issued by Strava.
    /// </summary>
    public string? ClientId { get; set; }

    /// <summary>
    /// Gets or sets the OAuth2 client secret issued by Strava.
    /// </summary>
    public string? ClientSecret { get; set; }

    /// <summary>
    /// Gets or sets the OAuth2 redirect URI registered for the application.
    /// </summary>
    public string? RedirectUri { get; set; }

    /// <summary>
    /// Gets or sets the default key used when resolving or seeding tokens in <see cref="ITokenManager"/>.
    /// When omitted, <see cref="ClientId"/> is used.
    /// </summary>
    public string? DefaultTokenKey { get; set; }

    /// <summary>
    /// Gets or sets the base URL used for Strava API requests.
    /// Defaults to <see cref="DefaultApiBaseUrl"/>.
    /// </summary>
    public string ApiBaseUrl { get; set; } = DefaultApiBaseUrl;

    /// <summary>
    /// Gets the client-side rate limiting options.
    /// </summary>
    public StravaRateLimitOptions RateLimit { get; } = new();

    /// <summary>
    /// Gets the HTTP retry and resilience options.
    /// </summary>
    public StravaResilienceOptions Resilience { get; } = new();

    /// <summary>
    /// Gets or sets an optional <see cref="System.Net.Http.HttpClient"/> instance for standalone <see cref="StravaClient"/> usage.
    /// Ignored when using dependency injection; use <see cref="IStravaBuilder.ConfigureHttpClient(Action{HttpClient})"/> instead.
    /// </summary>
    public HttpClient? HttpClient { get; set; }

    /// <summary>
    /// Gets or sets an optional <see cref="ILoggerFactory"/> for standalone <see cref="StravaClient"/> usage.
    /// </summary>
    public ILoggerFactory? LoggerFactory { get; set; }

    /// <summary>
    /// Gets or sets an optional <see cref="ITokenStore"/> for standalone <see cref="StravaClient"/> usage.
    /// When omitted, an in-memory store is used.
    /// </summary>
    public ITokenStore? TokenStore { get; set; }

    internal string? EffectiveDefaultTokenKey =>
        string.IsNullOrWhiteSpace(DefaultTokenKey) ? ClientId : DefaultTokenKey;

    internal bool HasOAuthCredentials =>
        !string.IsNullOrWhiteSpace(ClientId) && !string.IsNullOrWhiteSpace(ClientSecret);

    internal StravaClientOptions Clone()
    {
        var copy = new StravaClientOptions
        {
            AccessToken = AccessToken,
            RefreshToken = RefreshToken,
            ExpiresAt = ExpiresAt,
            ClientId = ClientId,
            ClientSecret = ClientSecret,
            RedirectUri = RedirectUri,
            DefaultTokenKey = DefaultTokenKey,
            ApiBaseUrl = ApiBaseUrl,
            HttpClient = HttpClient,
            LoggerFactory = LoggerFactory,
            TokenStore = TokenStore
        };

        copy.RateLimit.Enabled = RateLimit.Enabled;
        copy.RateLimit.RequestsPerFifteenMinutes = RateLimit.RequestsPerFifteenMinutes;
        copy.RateLimit.RequestsPerDay = RateLimit.RequestsPerDay;

        copy.Resilience.MaxRetryAttempts = Resilience.MaxRetryAttempts;
        copy.Resilience.BaseDelay = Resilience.BaseDelay;
        copy.Resilience.MaxDelay = Resilience.MaxDelay;
        copy.Resilience.UseJitter = Resilience.UseJitter;

        return copy;
    }

    internal void Validate()
    {
        _ = StravaHttpClient.NormalizeApiBaseUrl(ApiBaseUrl);

        if (RateLimit.Enabled)
        {
            if (RateLimit.RequestsPerFifteenMinutes <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(RateLimit.RequestsPerFifteenMinutes),
                    RateLimit.RequestsPerFifteenMinutes,
                    "RequestsPerFifteenMinutes must be greater than zero when rate limiting is enabled.");
            }

            if (RateLimit.RequestsPerDay <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(RateLimit.RequestsPerDay),
                    RateLimit.RequestsPerDay,
                    "RequestsPerDay must be greater than zero when rate limiting is enabled.");
            }
        }
    }
}
