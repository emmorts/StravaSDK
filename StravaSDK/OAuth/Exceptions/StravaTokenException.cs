using StravaSDK.Clients.Exceptions;

namespace StravaSDK.OAuth.Exceptions;

public class StravaTokenException : StravaException
{
    public StravaTokenException() { }

    public StravaTokenException(string? message) : base(message ?? string.Empty) { }

    public StravaTokenException(string? message, Exception innerException)
        : base(message ?? string.Empty, innerException) { }
}
