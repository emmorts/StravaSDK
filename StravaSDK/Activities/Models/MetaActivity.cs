using System.Text.Json.Serialization;

namespace StravaSDK.Activities.Models;

public record MetaActivity
{
    [JsonPropertyName("id")] public long Id { get; init; }
}