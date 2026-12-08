using System.Text.Json.Serialization;

namespace StravaSDK.Common;

/// <summary>
/// The error body returned by the Strava API for unsuccessful requests.
/// </summary>
public record Fault
{
    /// <summary>
    /// Gets the human-readable error message.
    /// </summary>
    [JsonPropertyName("message")] public string Message { get; init; } = string.Empty;

    /// <summary>
    /// Gets the OAuth2 error code when present, for example <c>invalid_grant</c>.
    /// </summary>
    [JsonPropertyName("error")] public string? Error { get; init; }

    /// <summary>
    /// Gets the per-field validation errors when present.
    /// </summary>
    [JsonPropertyName("errors")] public List<Error>? Errors { get; init; }

    /// <summary>
    /// Returns the message, appending the validation errors when any are present.
    /// </summary>
    /// <returns>The formatted fault description.</returns>
    public override string ToString() =>
        Errors is null || Errors.Count == 0
            ? Message
            : $"{Message}, Errors = {string.Join(',', Errors)}";
}
