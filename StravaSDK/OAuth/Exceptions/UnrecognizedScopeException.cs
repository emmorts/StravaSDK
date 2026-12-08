namespace StravaSDK.OAuth.Exceptions;

/// <summary>
/// The exception thrown when a <see cref="Models.Scope"/> value cannot be mapped to a Strava scope name.
/// </summary>
public class UnrecognizedScopeException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UnrecognizedScopeException"/> class.
    /// </summary>
    public UnrecognizedScopeException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UnrecognizedScopeException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public UnrecognizedScopeException(string? message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UnrecognizedScopeException"/> class with a specified error message
    /// and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public UnrecognizedScopeException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}
