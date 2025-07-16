using System.Text;
using System.Web;
using StravaSDK.Clients;
using StravaSDK.Configuration;
using StravaSDK.Subscriptions.Exceptions;
using StravaSDK.Subscriptions.Models;

namespace StravaSDK.Subscriptions;

public class SubscriptionService(IStravaConfiguration configuration, IStravaHttpClient stravaHttpClient)
    : StravaService<SubscriptionService>(configuration, stravaHttpClient), ISubscriptionService
{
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
        var oauth2Config = Configuration as IOAuth2Configuration ?? throw new InvalidOperationException("Subscription operations require IOAuth2Configuration");
        
        url.Append($"?client_id={oauth2Config.ClientId}");
        url.Append($"&client_secret={oauth2Config.ClientSecret}");
        url.Append($"&callback_url={HttpUtility.UrlEncode(callbackUrl)}");
        url.Append($"&verify_token={verifyToken}");
        
        var subscription = await HttpClient.PostAsync<Subscription>(url.ToString(), cancellationToken);
        if (subscription == null)
        {
            throw new SubscriptionException("Received null response from Strava when attempting to create a new subscription");
        }

        return subscription.Id;
    }

    public async Task<IEnumerable<Subscription>> ListSubscriptionsAsync(CancellationToken cancellationToken)
    {
        var url = new StringBuilder("push_subscriptions");
        var oauth2Config = Configuration as IOAuth2Configuration ?? throw new InvalidOperationException("Subscription operations require IOAuth2Configuration");
        
        url.Append($"?client_id={oauth2Config.ClientId}");
        url.Append($"&client_secret={oauth2Config.ClientSecret}");
        
        var subscriptions = await HttpClient.GetAsync<IEnumerable<Subscription>>(url.ToString(), cancellationToken);
        if (subscriptions == null)
        {
            throw new SubscriptionException("Received null response from Strava when listing subscriptions");
        }

        return subscriptions;
    }

    public async Task DeleteSubscriptionAsync(int id, CancellationToken cancellationToken)
    {
        var url = new StringBuilder($"push_subscriptions/{id}");
        var oauth2Config = Configuration as IOAuth2Configuration ?? throw new InvalidOperationException("Subscription operations require IOAuth2Configuration");
        
        url.Append($"?client_id={oauth2Config.ClientId}");
        url.Append($"&client_secret={oauth2Config.ClientSecret}");

        await HttpClient.DeleteAsync(url.ToString(), cancellationToken);
    }
}