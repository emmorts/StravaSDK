namespace StravaSDK.Authentication;

/// <summary>
/// Simple bearer token authentication implementation.
/// </summary>
public class BearerAuthentication : IAuthentication
{
    /// <inheritdoc />
    public string AccessToken { get; }

    /// <summary>
    /// Initializes a new instance of the BearerAuthentication class.
    /// </summary>
    /// <param name="accessToken">The access token to use for authentication.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="accessToken"/> is null.</exception>
    public BearerAuthentication(string accessToken)
    {
        AccessToken = accessToken ?? throw new ArgumentNullException(nameof(accessToken));
    }
}