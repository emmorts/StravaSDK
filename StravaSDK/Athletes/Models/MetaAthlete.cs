using System.Text.Json.Serialization;

namespace StravaSDK.Athletes.Models;

public record MetaAthlete
{
    [JsonPropertyName("id")] public long Id { get; init; }
}
