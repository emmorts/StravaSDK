using StravaSDK.Subscriptions.Models;

namespace StravaSDK.Subscriptions;

public interface ISubscriptionService
{
    /// <summary>
    /// Create a new push subscription.
    /// </summary>
    /// <param name="callbackUrl">Address where webhook events will be sent; maximum length of 255 characters.</param>
    /// <param name="verifyToken">String for client security. An identical string will be included in the validation request made by Strava's subscription service. </param>
    /// <param name="cancellationToken"></param>
    /// <returns>ID of the newly created subscription</returns>
    Task<int> CreateSubscriptionAsync(string callbackUrl, string verifyToken, CancellationToken cancellationToken);

    /// <summary>
    /// Get a list of all active push subscriptions.
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns>List of active subscriptions</returns>
    Task<IEnumerable<Subscription>> ListSubscriptionsAsync(CancellationToken cancellationToken);
    
    /// <summary>
    /// Delete specified subscription.
    /// </summary>
    /// <param name="id">ID of a push subscription to delete.</param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    Task DeleteSubscriptionAsync(int id, CancellationToken cancellationToken);
}