using System.Text;
using System.Web;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.OAuth.Exceptions;
using StravaSDK.OAuth.Models;

namespace StravaSDK.OAuth;

public sealed class OAuthService : StravaService<OAuthService>, IOAuthService
{
    public OAuthService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
        : base(configuration, stravaHttpClient)
    {
    }
    
    public async Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(refreshToken))
        {
            throw new ArgumentNullException(nameof(refreshToken));
        }
        
        var url = new StringBuilder("oauth/token");
        var oauth2Config = Configuration as IOAuth2Configuration ?? throw new InvalidOperationException("OAuth2 operations require IOAuth2Configuration");
        
        url.Append($"?client_id={oauth2Config.ClientId}");
        url.Append($"&client_secret={oauth2Config.ClientSecret}");
        url.Append($"&grant_type=refresh_token");
        url.Append($"&refresh_token={refreshToken}");
        
        var response = await HttpClient.PostAsync<RefreshTokenResponse>(url.ToString(), cancellationToken);
        if (response == null)
        {
            throw new StravaTokenException("Received null response from Strava when refreshing token");
        }

        return response;
    }

    public Uri GetRequestAccessUri(Scope scopes)
    {
        return GetRequestAccessUri(scopes, null, null);
    }

    public Uri GetRequestAccessUri(Scope scopes, string? state, object? additionalRedirectParameters = null)
    {
        var oauth2Config = Configuration as IOAuth2Configuration ?? throw new InvalidOperationException("OAuth2 operations require IOAuth2Configuration");
        
        var url = new StringBuilder("https://www.strava.com/oauth/authorize");
        
        url.Append($"?client_id={oauth2Config.ClientId}");
        url.Append($"&redirect_uri={GetEncodedRedirectUrl(Configuration.RedirectUri!, additionalRedirectParameters)}");
        url.Append($"&response_type=code");
        url.Append($"&scope={GetScopeString(scopes)}");
        url.Append($"&approval_prompt=auto");

        if (!string.IsNullOrEmpty(state))
        {
            url.Append($"&state={state}");
        }
        
        return new Uri(url.ToString());
    }

    public async Task<GetTokenResponse> GetTokenAsync(string code, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(code))
        {
            throw new ArgumentNullException(nameof(code));
        }
        
        var url = new StringBuilder("oauth/token");
        var oauth2Config = Configuration as IOAuth2Configuration ?? throw new InvalidOperationException("OAuth2 operations require IOAuth2Configuration");
        
        url.Append($"?client_id={oauth2Config.ClientId}");
        url.Append($"&client_secret={oauth2Config.ClientSecret}");
        url.Append($"&grant_type=authorization_code");
        url.Append($"&code={code}");
        
        var response = await HttpClient.PostAsync<GetTokenResponse>(url.ToString(), cancellationToken);
        if (response == null)
        {
            throw new StravaTokenException("Received null response from Strava when attempting to fetch authorization token");
        }

        return response;
    }

    public Task DeauthorizeAsync(string accessToken, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(accessToken))
        {
            throw new ArgumentNullException(nameof(accessToken));
        }
        
        var url = new StringBuilder("https://www.strava.com/oauth/deauthorize");
        
        url.Append($"?access_token={accessToken}");
        
        return HttpClient.PostAsync(url.ToString(), cancellationToken);
    }

    private static string GetScopeString(Scope scopes)
    {
        var listOfScopes = Enum.GetValues(typeof(Scope))
            .Cast<Scope>()
            .Where(s => scopes.HasFlag(s))
            .Select(MapScope)
            .ToList();

        return string.Join(",", listOfScopes);
    }

    private static string MapScope(Scope scope)
    {
        if (scope.HasFlag(Scope.Read))
        {
            return "read";
        }
        
        if (scope.HasFlag(Scope.ReadAll))
        {
            return "read_all";
        }

        if (scope.HasFlag(Scope.ActivityRead))
        {
            return "activity:read";
        }

        if (scope.HasFlag(Scope.ActivityReadAll))
        {
            return "activity:read_all";
        }
        
        if (scope.HasFlag(Scope.ActivityWrite))
        {
            return "activity:write";
        }
        
        if (scope.HasFlag(Scope.ProfileReadAll))
        {
            return "profile:read_all";
        }
        
        if (scope.HasFlag(Scope.ProfileWrite))
        {
            return "profile:write";
        }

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
                    parameters.Add($"{property.Name}={value}");
                }
            }
        }

        url.Append(redirectUrl.Contains('?')
            ? $"&{string.Join("&", parameters)}"
            : $"?{string.Join("&", parameters)}");

        return HttpUtility.UrlEncode(url.ToString());
    }
}