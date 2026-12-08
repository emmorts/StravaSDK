namespace StravaSDK.Subscriptions.Exceptions;

/// <summary>
/// The exception thrown when a push subscription operation fails because Strava returns an unexpected response.
/// </summary>
public class SubscriptionException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SubscriptionException"/> class.
    /// </summary>
    public SubscriptionException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SubscriptionException"/> class with the specified message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public SubscriptionException(string? message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SubscriptionException"/> class with the specified message and inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this exception.</param>
    public SubscriptionException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}
