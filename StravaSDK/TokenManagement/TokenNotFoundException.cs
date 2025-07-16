namespace StravaSDK.TokenManagement;

/// <summary>
/// Exception thrown when a token is not found for a user.
/// </summary>
public sealed class TokenNotFoundException : Exception
{
    /// <summary>
    /// Initializes a new instance of the TokenNotFoundException class.
    /// </summary>
    public TokenNotFoundException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the TokenNotFoundException class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public TokenNotFoundException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the TokenNotFoundException class with a specified error message and inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public TokenNotFoundException(string message, Exception innerException) : base(message, innerException)
    {
    }
}