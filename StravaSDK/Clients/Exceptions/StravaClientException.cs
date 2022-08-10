using StravaSDK.Common;

namespace StravaSDK.Clients.Exceptions;

public class StravaClientException : Exception
{
    public StravaClientException(Fault? fault) : base($"Fault: {fault}")
    {
    }
}