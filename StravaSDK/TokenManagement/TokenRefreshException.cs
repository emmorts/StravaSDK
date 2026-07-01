using StravaSDK.Clients.Exceptions;

namespace StravaSDK.TokenManagement;

public sealed class TokenRefreshException : StravaException
{
    public TokenRefreshException() { }
    public TokenRefreshException(string message) : base(message) { }
    public TokenRefreshException(string message, Exception innerException) : base(message, innerException) { }
}
