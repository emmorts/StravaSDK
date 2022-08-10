namespace StravaSDK.OAuth.Exceptions;

public class StravaRefreshTokenException : Exception
{
    public StravaRefreshTokenException()
    {
    }

    public StravaRefreshTokenException(string? message) : base(message)
    {
    }

    public StravaRefreshTokenException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}