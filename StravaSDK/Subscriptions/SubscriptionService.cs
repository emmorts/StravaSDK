using System.Text;
using System.Web;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.Subscriptions.Exceptions;
using StravaSDK.Subscriptions.Models;

namespace StravaSDK.Subscriptions;

/// <summary>
/// Service for managing Strava push (webhook) subscriptions for an API application.
/// </summary>
/// <param name="configuration">The Strava configuration; it must implement <see cref="IOAuth2Configuration"/> for subscription operations.</param>
/// <param name="authClient">The client that sends application-level requests to the Strava API.</param>
public class SubscriptionService(IStravaConfiguration configuration, IAuthenticationApiClient authClient)
    : ISubscriptionService
{
    /// <inheritdoc />
    public async Task<int> CreateSubscriptionAsync(string callbackUrl, string verifyToken, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(callbackUrl))
        {
            throw new ArgumentNullException(nameof(callbackUrl));
        }
        
        if (string.IsNullOrEmpty(verifyToken))
        {
            throw new ArgumentNullException(nameof(verifyToken));
        }
        
        var url = new StringBuilder("push_subscriptions");
        var oauth2Config = configuration as IOAuth2Configuration ?? throw new InvalidOperationException("Subscription operations require IOAuth2Configuration");
        
        url.Append($"?client_id={oauth2Config.ClientId}");
        url.Append($"&client_secret={oauth2Config.ClientSecret}");
        url.Append($"&callback_url={HttpUtility.UrlEncode(callbackUrl)}");
        url.Append($"&verify_token={HttpUtility.UrlEncode(verifyToken)}");
        
        var subscription = await authClient.PostAsync<Subscription>(url.ToString(), cancellationToken);
        if (subscription == null)
        {
            throw new SubscriptionException("Received null response from Strava when attempting to create a new subscription");
        }

        return subscription.Id;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Subscription>> ListSubscriptionsAsync(CancellationToken cancellationToken)
    {
        var url = new StringBuilder("push_subscriptions");
        var oauth2Config = configuration as IOAuth2Configuration ?? throw new InvalidOperationException("Subscription operations require IOAuth2Configuration");
        
        url.Append($"?client_id={oauth2Config.ClientId}");
        url.Append($"&client_secret={oauth2Config.ClientSecret}");
        
        var subscriptions = await authClient.GetAsync<IEnumerable<Subscription>>(url.ToString(), cancellationToken);
        if (subscriptions == null)
        {
            throw new SubscriptionException("Received null response from Strava when listing subscriptions");
        }

        return subscriptions;
    }

    /// <inheritdoc />
    public async Task DeleteSubscriptionAsync(int id, CancellationToken cancellationToken)
    {
        var url = new StringBuilder($"push_subscriptions/{id}");
        var oauth2Config = configuration as IOAuth2Configuration ?? throw new InvalidOperationException("Subscription operations require IOAuth2Configuration");
        
        url.Append($"?client_id={oauth2Config.ClientId}");
        url.Append($"&client_secret={oauth2Config.ClientSecret}");

        await authClient.DeleteAsync(url.ToString(), cancellationToken);
    }
}
