namespace StravaSDK.OAuth.Exceptions;

public class UnrecognizedScopeException : Exception
{
    public UnrecognizedScopeException()
    {
    }

    public UnrecognizedScopeException(string? message) : base(message)
    {
    }

    public UnrecognizedScopeException(string? message, Exception? innerException) : base(message, innerException)
    {
    }
}