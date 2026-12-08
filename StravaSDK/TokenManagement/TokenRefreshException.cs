using StravaSDK.Clients.Exceptions;

namespace StravaSDK.TokenManagement;

/// <summary>
/// The exception thrown when an access token could not be refreshed.
/// </summary>
/// <remarks>
/// A terminal failure, such as an invalid or revoked refresh token, means the athlete must authorize
/// the application again.
/// </remarks>
public sealed class TokenRefreshException : StravaException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TokenRefreshException"/> class.
    /// </summary>
    public TokenRefreshException() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TokenRefreshException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public TokenRefreshException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TokenRefreshException"/> class with a specified error message
    /// and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public TokenRefreshException(string message, Exception innerException) : base(message, innerException) { }
}
