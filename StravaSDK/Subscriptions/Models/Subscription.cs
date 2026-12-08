using System.Text.Json.Serialization;
using StravaSDK.Common;

namespace StravaSDK.Subscriptions.Models;

/// <summary>
/// Represents a Strava push (webhook) subscription.
/// </summary>
public record Subscription
{
    /// <summary>
    /// The unique identifier of the push subscription.
    /// </summary>
    [JsonPropertyName("id")] public int Id { get; set; }

    /// <summary>
    /// The resource state of the returned object.
    /// </summary>
    [JsonPropertyName("resource_state")] public ResourceState ResourceState { get; set; }

    /// <summary>
    /// The identifier of the API application that owns the subscription.
    /// </summary>
    [JsonPropertyName("application_id")] public int ApplicationId { get; set; }

    /// <summary>
    /// The URL to which Strava sends webhook events.
    /// </summary>
    [JsonPropertyName("callback_url")] public string? CallbackUrl { get; set; }

    /// <summary>
    /// The time at which the subscription was created.
    /// </summary>
    [JsonPropertyName("created_at")] public DateTime CreatedAt { get; set; }

    /// <summary>
    /// The time at which the subscription was last updated.
    /// </summary>
    [JsonPropertyName("updated_at")] public DateTime UpdatedAt { get; set; }
}
