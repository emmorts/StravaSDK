namespace StravaSDK.Clients.Exceptions;

/// <summary>
/// Base exception for all Strava SDK errors.
/// </summary>
public abstract class StravaException : Exception
{
    protected StravaException() : base(string.Empty)
    {
    }

    protected StravaException(string message) : base(message)
    {
    }

    protected StravaException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
