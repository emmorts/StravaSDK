using StravaSDK.Subscriptions.Models;

namespace StravaSDK.Subscriptions;

/// <summary>
/// Service for managing Strava push (webhook) subscriptions for an API application.
/// </summary>
/// <remarks>
/// Operations require the application's OAuth2 client credentials, so the configured
/// <see cref="StravaSDK.Configuration.IStravaConfiguration"/> must implement
/// <see cref="StravaSDK.Configuration.IOAuth2Configuration"/>.
/// </remarks>
public interface ISubscriptionService
{
    /// <summary>
    /// Creates a new push subscription. Strava sends a validation request to the callback URL before activating the subscription.
    /// </summary>
    /// <param name="callbackUrl">The address where webhook events are sent; maximum length of 255 characters.</param>
    /// <param name="verifyToken">A client-chosen string included in the validation request Strava makes to <paramref name="callbackUrl"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the newly created subscription.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="callbackUrl"/> or <paramref name="verifyToken"/> is null or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the configuration does not implement <see cref="StravaSDK.Configuration.IOAuth2Configuration"/>.</exception>
    /// <exception cref="StravaSDK.Subscriptions.Exceptions.SubscriptionException">Thrown when Strava returns no subscription in its response.</exception>
    Task<int> CreateSubscriptionAsync(string callbackUrl, string verifyToken, CancellationToken cancellationToken);

    /// <summary>
    /// Gets all active push subscriptions for the application.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The active subscriptions.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the configuration does not implement <see cref="StravaSDK.Configuration.IOAuth2Configuration"/>.</exception>
    /// <exception cref="StravaSDK.Subscriptions.Exceptions.SubscriptionException">Thrown when Strava returns no subscription list in its response.</exception>
    Task<IEnumerable<Subscription>> ListSubscriptionsAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Deletes the specified push subscription.
    /// </summary>
    /// <param name="id">The identifier of the push subscription to delete.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when Strava has deleted the subscription.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the configuration does not implement <see cref="StravaSDK.Configuration.IOAuth2Configuration"/>.</exception>
    Task DeleteSubscriptionAsync(int id, CancellationToken cancellationToken);
}
