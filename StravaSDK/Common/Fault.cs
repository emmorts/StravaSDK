using System.Text.Json.Serialization;

namespace StravaSDK.Common;

public record Fault
{
    [JsonPropertyName("message")] public string Message { get; init; } = string.Empty;
    [JsonPropertyName("error")] public string? Error { get; init; }
    [JsonPropertyName("errors")] public List<Error>? Errors { get; init; }

    public override string ToString() =>
        Errors is null || Errors.Count == 0
            ? Message
            : $"{Message}, Errors = {string.Join(',', Errors)}";
}
