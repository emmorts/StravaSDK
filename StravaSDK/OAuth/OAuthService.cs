using System.Text;
using System.Web;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.OAuth.Exceptions;
using StravaSDK.OAuth.Models;

namespace StravaSDK.OAuth;

/// <summary>
/// Default <see cref="IOAuthService"/> implementation that talks to Strava's OAuth endpoints.
/// </summary>
/// <param name="configuration">The Strava configuration, which must implement <see cref="IOAuth2Configuration"/> for OAuth operations.</param>
/// <param name="authClient">The lightweight HTTP client used to call the authentication endpoints.</param>
public sealed class OAuthService(IStravaConfiguration configuration, IAuthenticationApiClient authClient)
    : IOAuthService
{
    /// <inheritdoc />
    public async Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(refreshToken))
        {
            throw new ArgumentNullException(nameof(refreshToken));
        }
        
        var url = new StringBuilder("oauth/token");
        var oauth2Config = configuration as IOAuth2Configuration ?? throw new InvalidOperationException("OAuth2 operations require IOAuth2Configuration");
        
        url.Append($"?client_id={oauth2Config.ClientId}");
        url.Append($"&client_secret={oauth2Config.ClientSecret}");
        url.Append($"&grant_type=refresh_token");
        url.Append($"&refresh_token={refreshToken}");
        
        var response = await authClient.PostAsync<RefreshTokenResponse>(url.ToString(), cancellationToken);
        if (response == null)
        {
            throw new StravaTokenException("Received null response from Strava when refreshing token");
        }

        return response;
    }

    /// <inheritdoc />
    public Uri GetRequestAccessUri(Scope scopes)
    {
        return GetRequestAccessUri(scopes, null, null);
    }

    /// <inheritdoc />
    public Uri GetRequestAccessUri(Scope scopes, string? state, object? additionalRedirectParameters = null)
    {
        var oauth2Config = configuration as IOAuth2Configuration ?? throw new InvalidOperationException("OAuth2 operations require IOAuth2Configuration");
        
        var url = new StringBuilder("https://www.strava.com/oauth/authorize");
        
        url.Append($"?client_id={oauth2Config.ClientId}");
        url.Append($"&redirect_uri={GetEncodedRedirectUrl(configuration.RedirectUri!, additionalRedirectParameters)}");
        url.Append($"&response_type=code");
        url.Append($"&scope={GetScopeString(scopes)}");
        url.Append($"&approval_prompt=auto");

        if (!string.IsNullOrEmpty(state))
        {
            url.Append($"&state={HttpUtility.UrlEncode(state)}");
        }
        
        return new Uri(url.ToString());
    }

    /// <inheritdoc />
    public async Task<GetTokenResponse> GetTokenAsync(string code, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(code))
        {
            throw new ArgumentNullException(nameof(code));
        }
        
        var url = new StringBuilder("oauth/token");
        var oauth2Config = configuration as IOAuth2Configuration ?? throw new InvalidOperationException("OAuth2 operations require IOAuth2Configuration");
        
        url.Append($"?client_id={oauth2Config.ClientId}");
        url.Append($"&client_secret={oauth2Config.ClientSecret}");
        url.Append($"&grant_type=authorization_code");
        url.Append($"&code={code}");
        
        var response = await authClient.PostAsync<GetTokenResponse>(url.ToString(), cancellationToken);
        if (response == null)
        {
            throw new StravaTokenException("Received null response from Strava when attempting to fetch authorization token");
        }

        return response;
    }

    /// <inheritdoc />
    public Task DeauthorizeAsync(string accessToken, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(accessToken))
        {
            throw new ArgumentNullException(nameof(accessToken));
        }
        
        var url = new StringBuilder("https://www.strava.com/oauth/deauthorize");
        
        url.Append($"?access_token={accessToken}");
        
        return authClient.PostAsync(url.ToString(), cancellationToken);
    }

    /// <inheritdoc />
    public async Task RevokeTokenAsync(string token, bool isRefreshToken = false, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(token))
        {
            throw new ArgumentNullException(nameof(token));
        }

        var oauth2Config = configuration as IOAuth2Configuration
            ?? throw new InvalidOperationException("OAuth2 operations require IOAuth2Configuration");
        if (string.IsNullOrEmpty(oauth2Config.ClientId) || string.IsNullOrEmpty(oauth2Config.ClientSecret))
        {
            throw new InvalidOperationException("ClientId and ClientSecret are required to revoke a token.");
        }

        using var content = new FormUrlEncodedContent(
        [
            new KeyValuePair<string, string>("token", token),
            new KeyValuePair<string, string>("token_type_hint", isRefreshToken ? "refresh_token" : "access_token")
        ]);

        await authClient.PostAsync(
            "https://www.strava.com/oauth/revoke",
            content,
            oauth2Config.ClientId,
            oauth2Config.ClientSecret,
            cancellationToken);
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

        if (parameters.Any())
        {
            url.Append(redirectUrl.Contains('?')
                ? $"&{string.Join("&", parameters)}"
                : $"?{string.Join("&", parameters)}");
        }

        return HttpUtility.UrlEncode(url.ToString());
    }
}