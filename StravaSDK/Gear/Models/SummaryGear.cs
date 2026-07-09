using System.Text.Json.Serialization;
using StravaSDK.Common;

namespace StravaSDK.Gear.Models;

public record SummaryGear
{
    [JsonPropertyName("id")] public string? Id { get; init; }
    [JsonPropertyName("primary")] public bool Primary { get; init; }
    [JsonPropertyName("name")] public string? Name { get; init; }
    [JsonPropertyName("distance")] public decimal Distance { get; init; }
    [JsonPropertyName("resource_state")] public ResourceState ResourceState { get; init; }
}