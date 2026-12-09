using StravaSDK.Subscriptions.Models;

namespace StravaSDK.Subscriptions;

/// <summary>
/// Service for managing Strava push (webhook) subscriptions for an API application.
/// </summary>
/// <remarks>
/// Operations require <see cref="StravaClientOptions.ClientId"/> and <see cref="StravaClientOptions.ClientSecret"/>
/// to be configured.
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
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="callbackUrl"/> or <paramref name="verifyToken"/> is <see langword="null"/> or empty.</exception>
    /// <exception cref="InvalidOperationException">Thrown when OAuth client credentials are not configured.</exception>
    /// <exception cref="StravaSDK.Subscriptions.Exceptions.SubscriptionException">Thrown when Strava returns no subscription in its response.</exception>
    Task<int> CreateAsync(string callbackUrl, string verifyToken, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets all active push subscriptions for the application.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The active subscriptions.</returns>
    /// <exception cref="InvalidOperationException">Thrown when OAuth client credentials are not configured.</exception>
    /// <exception cref="StravaSDK.Subscriptions.Exceptions.SubscriptionException">Thrown when Strava returns no subscription list in its response.</exception>
    Task<IReadOnlyList<Subscription>> ListAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes the specified push subscription.
    /// </summary>
    /// <param name="id">The identifier of the push subscription to delete.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when Strava has deleted the subscription.</returns>
    /// <exception cref="InvalidOperationException">Thrown when OAuth client credentials are not configured.</exception>
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
