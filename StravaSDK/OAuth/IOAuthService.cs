using StravaSDK.OAuth.Models;

namespace StravaSDK.OAuth;

public interface IOAuthService
{
    /// <summary>
    /// Attempts to get an access token from the given refresh token.
    /// </summary>
    /// <param name="refreshToken"></param>
    /// <param name="cancellationToken"></param>
    /// <returns>A newly issued access token.</returns>
    Task<RefreshTokenResponse> RefreshTokenAsync(string refreshToken, CancellationToken cancellationToken);
}