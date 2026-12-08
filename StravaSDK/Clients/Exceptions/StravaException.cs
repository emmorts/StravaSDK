namespace StravaSDK.Clients.Exceptions;

/// <summary>
/// Base exception for all Strava SDK errors.
/// </summary>
public abstract class StravaException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StravaException"/> class with an empty message.
    /// </summary>
    protected StravaException() : base(string.Empty)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StravaException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    protected StravaException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="StravaException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The exception that caused this error.</param>
    protected StravaException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
