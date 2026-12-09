using StravaSDK.Clients.Exceptions;

namespace StravaSDK.Clients;

internal static class StravaResponseGuard
{
    internal static T Require<T>(T? value, string operationName) where T : class =>
        value ?? throw new StravaException($"Strava returned an empty response for {operationName}.");
}
