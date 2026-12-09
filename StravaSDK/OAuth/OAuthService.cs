using System.Text;
using System.Web;
using StravaSDK.Clients;
using StravaSDK.OAuth.Exceptions;
using StravaSDK.OAuth.Models;
using StravaSDK.TokenManagement;

namespace StravaSDK.OAuth;

/// <summary>
/// Default <see cref="IOAuthService"/> implementation that talks to Strava's OAuth endpoints.
/// </summary>
public sealed class OAuthService : IOAuthService
{
    private readonly StravaClientOptions _options;
    private readonly IAuthenticationApiClient _authClient;
    private readonly ITokenManager? _tokenManager;
    private readonly string? _defaultTokenKey;

    /// <summary>
    /// Initializes a new instance of the <see cref="OAuthService"/> class.
    /// </summary>
    /// <param name="options">The client options containing OAuth client credentials and redirect URI.</param>
    /// <param name="authClient">The lightweight HTTP client used to call the authentication endpoints.</param>
    /// <param name="tokenManager">Optional token manager used to automatically persist exchanged tokens.</param>
    /// <param name="defaultTokenKey">Optional default key used when persisting exchanged tokens.</param>
    public OAuthService(
        StravaClientOptions options,
        IAuthenticationApiClient authClient,
        ITokenManager? tokenManager = null,
        string? defaultTokenKey = null)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _authClient = authClient ?? throw new ArgumentNullException(nameof(authClient));
        _tokenManager = tokenManager;
        _defaultTokenKey = defaultTokenKey;
    }

    internal OAuthService WithDefaultTokenKey(string tokenKey) =>
        new(_options, _authClient, _tokenManager, tokenKey);

    /// <inheritdoc />
    public Uri GetAuthorizationUri(Scope scopes, string? state = null, object? additionalRedirectParameters = null)
    {
        if (string.IsNullOrWhiteSpace(_options.ClientId))
        {
            throw new InvalidOperationException("OAuth authorization URL generation requires ClientId to be configured.");
        }

        if (string.IsNullOrWhiteSpace(_options.RedirectUri))
        {
            throw new InvalidOperationException("OAuth authorization URL generation requires RedirectUri to be configured.");
        }

        var url = new StringBuilder("https://www.strava.com/oauth/authorize");

        url.Append($"?client_id={Uri.EscapeDataString(_options.ClientId)}");
        url.Append($"&redirect_uri={GetEncodedRedirectUrl(_options.RedirectUri, additionalRedirectParameters)}");
        url.Append("&response_type=code");
        url.Append($"&scope={GetScopeString(scopes)}");
        url.Append("&approval_prompt=auto");

        if (!string.IsNullOrEmpty(state))
        {
            url.Append($"&state={Uri.EscapeDataString(state)}");
        }

        return new Uri(url.ToString());
    }

    /// <inheritdoc />
    public async Task<GetTokenResponse> ExchangeCodeAsync(
        string code,
        string? tokenKey = null,
        bool storeToken = true,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(code);
        EnsureOAuthCredentials();

        using var content = new FormUrlEncodedContent(
        [
            new KeyValuePair<string, string>("client_id", _options.ClientId!),
            new KeyValuePair<string, string>("client_secret", _options.ClientSecret!),
            new KeyValuePair<string, string>("grant_type", "authorization_code"),
            new KeyValuePair<string, string>("code", code)
        ]);

        var response = await _authClient.PostAsync<GetTokenResponse>("oauth/token", content, cancellationToken).ConfigureAwait(false);
        if (response == null)
        {
            throw new StravaTokenException("Received null response from Strava when attempting to fetch authorization token");
        }

        if (storeToken && _tokenManager is not null)
        {
            var effectiveKey = tokenKey ?? _defaultTokenKey ?? _options.EffectiveDefaultTokenKey;
            if (!string.IsNullOrWhiteSpace(effectiveKey))
            {
                await _tokenManager
                    .StoreTokenAsync(effectiveKey, OAuthToken.FromGetTokenResponse(response), cancellationToken)
                    .ConfigureAwait(false);
            }
        }

        return response;
    }

    /// <inheritdoc />
    public async Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(refreshToken);
        EnsureOAuthCredentials();

        using var content = new FormUrlEncodedContent(
        [
            new KeyValuePair<string, string>("client_id", _options.ClientId!),
            new KeyValuePair<string, string>("client_secret", _options.ClientSecret!),
            new KeyValuePair<string, string>("grant_type", "refresh_token"),
            new KeyValuePair<string, string>("refresh_token", refreshToken)
        ]);

        var response = await _authClient.PostAsync<RefreshTokenResponse>("oauth/token", content, cancellationToken).ConfigureAwait(false);
        if (response == null)
        {
            throw new StravaTokenException("Received null response from Strava when refreshing token");
        }

        return response;
    }

    /// <inheritdoc />
    public async Task RevokeTokenAsync(string token, bool isRefreshToken = false, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(token);
        EnsureOAuthCredentials();

        using var content = new FormUrlEncodedContent(
        [
            new KeyValuePair<string, string>("token", token),
            new KeyValuePair<string, string>("token_type_hint", isRefreshToken ? "refresh_token" : "access_token")
        ]);

        await _authClient.PostAsync(
            "https://www.strava.com/oauth/revoke",
            content,
            _options.ClientId!,
            _options.ClientSecret!,
            cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public Task DeauthorizeAsync(string accessToken, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrEmpty(accessToken);

        var url = $"https://www.strava.com/oauth/deauthorize?access_token={Uri.EscapeDataString(accessToken)}";
        return _authClient.PostAsync(url, cancellationToken);
    }

    private void EnsureOAuthCredentials()
    {
        if (!_options.HasOAuthCredentials)
        {
            throw new InvalidOperationException("OAuth2 operations require ClientId and ClientSecret to be configured.");
        }
    }

    private static string GetScopeString(Scope scopes)
    {
        var listOfScopes = Enum.GetValues<Scope>()
            .Where(s => scopes.HasFlag(s))
            .Select(MapScope)
            .ToList();

        return string.Join(",", listOfScopes);
    }

    private static string MapScope(Scope scope)
    {
        if (scope.HasFlag(Scope.Read)) return "read";
        if (scope.HasFlag(Scope.ReadAll)) return "read_all";
        if (scope.HasFlag(Scope.ActivityRead)) return "activity:read";
        if (scope.HasFlag(Scope.ActivityReadAll)) return "activity:read_all";
        if (scope.HasFlag(Scope.ActivityWrite)) return "activity:write";
        if (scope.HasFlag(Scope.ProfileReadAll)) return "profile:read_all";
        if (scope.HasFlag(Scope.ProfileWrite)) return "profile:write";

        throw new UnrecognizedScopeException($"Unrecognized scope '{scope}'");
    }

    private static string GetEncodedRedirectUrl(string redirectUrl, object? additionalRedirectParameters)
    {
        var url = new StringBuilder(redirectUrl);
        var parameters = new List<string>();

        if (additionalRedirectParameters is not null)
        {
            var properties = additionalRedirectParameters.GetType().GetProperties();
            foreach (var property in properties)
            {
                var value = property.GetValue(additionalRedirectParameters);
                if (value is not null)
                {
                    parameters.Add($"{HttpUtility.UrlEncode(property.Name)}={HttpUtility.UrlEncode(value.ToString())}");
                }
            }
        }

        if (parameters.Count > 0)
        {
            url.Append(redirectUrl.Contains('?')
                ? $"&{string.Join("&", parameters)}"
                : $"?{string.Join("&", parameters)}");
        }

        return HttpUtility.UrlEncode(url.ToString());
    }
}
