using StravaSDK.Clients.Exceptions;

namespace StravaSDK.OAuth.Exceptions;

/// <summary>
/// The exception thrown when Strava's OAuth token endpoints return an unusable response.
/// </summary>
public class StravaTokenException : StravaException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StravaTokenException"/> class.
    /// </summary>
    public StravaTokenException() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="StravaTokenException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public StravaTokenException(string? message) : base(message ?? string.Empty) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="StravaTokenException"/> class with a specified error message
    /// and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public StravaTokenException(string? message, Exception innerException)
        : base(message ?? string.Empty, innerException) { }
}
