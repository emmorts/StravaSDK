namespace StravaSDK.Clients;

/// <summary>
/// Defines a simple HTTP client specifically for authentication requests to prevent circular dependencies.
/// </summary>
public interface IAuthenticationApiClient
{
    Task<TResult?> GetAsync<TResult>(string url, CancellationToken cancellationToken = default);
    Task<TResult?> PostAsync<TResult>(string url, CancellationToken cancellationToken = default);
    Task PostAsync(string url, CancellationToken cancellationToken = default);
    Task PostAsync(string url, HttpContent content, string userName, string password, CancellationToken cancellationToken = default);
    Task DeleteAsync(string url, CancellationToken cancellationToken = default);
}