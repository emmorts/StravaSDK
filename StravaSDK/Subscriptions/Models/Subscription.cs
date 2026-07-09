using System.Text.Json.Serialization;
using StravaSDK.Common;

namespace StravaSDK.Subscriptions.Models;

public record Subscription
{
    [JsonPropertyName("id")] public int Id { get; set; }
    [JsonPropertyName("resource_state")] public ResourceState ResourceState { get; set; }
    [JsonPropertyName("application_id")] public int ApplicationId { get; set; }
    [JsonPropertyName("callback_url")] public string? CallbackUrl { get; set; }
    [JsonPropertyName("created_at")] public DateTime CreatedAt { get; set; }
    [JsonPropertyName("updated_at")] public DateTime UpdatedAt { get; set; }
}