namespace StravaSDK.Authentication;

/// <summary>
/// Provides authentication capabilities for Strava API requests.
/// </summary>
public interface IAuthentication
{
    /// <summary>
    /// Gets the access token synchronously.
    /// </summary>
    /// <remarks>
    /// This property is maintained for backward compatibility. For new implementations,
    /// consider using <see cref="GetAccessTokenAsync"/> for better async support.
    /// </remarks>
    string AccessToken { get; }

    /// <summary>
    /// Gets a valid access token asynchronously, with automatic refresh if supported.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the access token.</returns>
    Task<string> GetAccessTokenAsync(CancellationToken cancellationToken = default)
    {
        return Task.FromResult(AccessToken);
    }
}