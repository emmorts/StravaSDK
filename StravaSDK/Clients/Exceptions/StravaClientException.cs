using StravaSDK.Common;

namespace StravaSDK.Clients.Exceptions;

public class StravaClientException(Fault? fault) : Exception($"Fault: {fault}");