namespace StravaSDK.OAuth.Exceptions;

public class StravaTokenException : Exception
{
    public StravaTokenException()
    {
    }

    public StravaTokenException(string? message) : base(message)
    {
    }

    public StravaTokenException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}