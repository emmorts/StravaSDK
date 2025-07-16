namespace StravaSDK.TokenManagement;

/// <summary>
/// Exception thrown when token refresh fails.
/// </summary>
public sealed class TokenRefreshException : Exception
{
    /// <summary>
    /// Initializes a new instance of the TokenRefreshException class.
    /// </summary>
    public TokenRefreshException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the TokenRefreshException class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public TokenRefreshException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the TokenRefreshException class with a specified error message and inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public TokenRefreshException(string message, Exception innerException) : base(message, innerException)
    {
    }
}