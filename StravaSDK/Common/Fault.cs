using System.Text.Json.Serialization;

namespace StravaSDK.Common;

public record Fault
{
    [JsonPropertyName("message")] public string Message { get; init; }
    [JsonPropertyName("errors")] public List<Error> Errors { get; init; }
    
    public override string ToString() => $"{Message}, Errors = {string.Join(',', Errors)}";
}