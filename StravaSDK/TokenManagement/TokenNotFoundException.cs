using StravaSDK.Clients.Exceptions;

namespace StravaSDK.TokenManagement;

public sealed class TokenNotFoundException : StravaException
{
    public TokenNotFoundException() { }
    public TokenNotFoundException(string message) : base(message) { }
    public TokenNotFoundException(string message, Exception innerException) : base(message, innerException) { }
}
