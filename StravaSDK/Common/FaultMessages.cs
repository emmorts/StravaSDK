namespace StravaSDK.Common;

/// <summary>
/// Selects the most useful message from a Strava error body.
/// </summary>
internal static class FaultMessages
{
    /// <summary>
    /// Returns a descriptive message for the fault, preferring a recognized OAuth2 or field
    /// validation error over the fault's own message; falls back to the supplied message.
    /// </summary>
    /// <param name="fallbackMessage">The message to use when the fault provides no better text.</param>
    /// <param name="fault">The optional error body.</param>
    /// <returns>The selected message.</returns>
    internal static string Format(string fallbackMessage, Fault? fault)
    {
        if (fault is null)
        {
            return fallbackMessage;
        }

        var descriptiveMessage = GetDescriptiveMessage(fault);
        if (descriptiveMessage is not null)
        {
            return descriptiveMessage;
        }

        return !string.IsNullOrWhiteSpace(fault.Message) && !IsGenericMessage(fault.Message)
            ? fault.Message
            : fallbackMessage;
    }

    private static string? GetDescriptiveMessage(Fault fault)
    {
        if (!string.IsNullOrWhiteSpace(fault.Error))
        {
            var oauthMessage = GetMessageForOAuthError(fault.Error);
            if (oauthMessage is not null)
            {
                return oauthMessage;
            }
        }

        if (fault.Errors is not { Count: > 0 })
        {
            return null;
        }

        foreach (var error in fault.Errors)
        {
            var message = GetMessageForError(error);
            if (message is not null)
            {
                return message;
            }
        }

        return null;
    }

    private static string? GetMessageForOAuthError(string error) =>
        error.ToLowerInvariant() switch
        {
            "invalid_grant" =>
                "The refresh token is invalid, expired, or was issued for a different Strava application. The user must re-authorize their account.",
            "invalid_client" =>
                "The Strava application credentials are invalid. Verify the client ID and client secret.",
            _ => null
        };

    private static string? GetMessageForError(Error error)
    {
        if (string.Equals(error.Code, "invalid", StringComparison.OrdinalIgnoreCase))
        {
            return error.Field.ToLowerInvariant() switch
            {
                "refresh_token" =>
                    "The refresh token is invalid, expired, or was issued for a different Strava application. The user must re-authorize their account.",
                "code" =>
                    "The authorization code is invalid or has expired. The user must re-authorize their account.",
                "client_id" or "client_secret" =>
                    "The Strava application credentials are invalid. Verify the client ID and client secret.",
                _ => null
            };
        }

        return null;
    }

    private static bool IsGenericMessage(string message) =>
        message.Equals("Bad Request", StringComparison.OrdinalIgnoreCase);
}
