using StravaSDK.Clients.Exceptions;

namespace StravaSDK.TokenManagement;

/// <summary>
/// The exception thrown when a token store contains no token for the requested key.
/// </summary>
public sealed class TokenNotFoundException : StravaException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TokenNotFoundException"/> class.
    /// </summary>
    public TokenNotFoundException() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TokenNotFoundException"/> class with a specified error message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public TokenNotFoundException(string message) : base(message) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TokenNotFoundException"/> class with a specified error message
    /// and a reference to the inner exception that is the cause of this exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that is the cause of the current exception.</param>
    public TokenNotFoundException(string message, Exception innerException) : base(message, innerException) { }
}
