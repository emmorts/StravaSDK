using System.Text;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.OAuth.Exceptions;
using StravaSDK.OAuth.Models;

namespace StravaSDK.OAuth;

public class OAuthService : IOAuthService
{
    private readonly IStravaHttpClient _client;
    private readonly IStravaConfiguration _configuration;
    
    public OAuthService(IStravaHttpClient stravaHttpClient, IStravaConfiguration configuration)
    {
        _client = stravaHttpClient;
        _configuration = configuration;
    }
    
    public async Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken)
    {
        var url = new StringBuilder("oauth/token");
        url.Append($"?client_id={_configuration.ClientId}");
        url.Append($"?client_secret={_configuration.ClientSecret}");
        url.Append($"&grant_type=refresh_token");
        url.Append($"&refresh_token={refreshToken}");
        
        var response = await _client.PostAsync<RefreshTokenResponse>(url.ToString(), cancellationToken);
        if (response == null)
        {
            throw new StravaRefreshTokenException("Received null response from Strava");
        }

        return response;
    }
}