using System.Text;
using System.Web;
using StravaSDK.Clients;
using StravaSDK.Subscriptions.Exceptions;
using StravaSDK.Subscriptions.Models;

namespace StravaSDK.Subscriptions;

/// <summary>
/// Service for managing Strava push (webhook) subscriptions for an API application.
/// </summary>
/// <param name="options">The client options containing the OAuth client credentials.</param>
/// <param name="authClient">The client that sends application-level requests to the Strava API.</param>
public sealed class SubscriptionService(StravaClientOptions options, IAuthenticationApiClient authClient)
    : ISubscriptionService
{
    private readonly StravaClientOptions _options = options ?? throw new ArgumentNullException(nameof(options));
    private readonly IAuthenticationApiClient _authClient = authClient ?? throw new ArgumentNullException(nameof(authClient));

    /// <inheritdoc />
    public async Task<int> CreateAsync(string callbackUrl, string verifyToken, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(callbackUrl))
        {
            throw new ArgumentNullException(nameof(callbackUrl));
        }

        if (string.IsNullOrEmpty(verifyToken))
        {
            throw new ArgumentNullException(nameof(verifyToken));
        }

        EnsureOAuthCredentials();

        var url = new StringBuilder("push_subscriptions");
        url.Append($"?client_id={_options.ClientId}");
        url.Append($"&client_secret={_options.ClientSecret}");
        url.Append($"&callback_url={HttpUtility.UrlEncode(callbackUrl)}");
        url.Append($"&verify_token={HttpUtility.UrlEncode(verifyToken)}");

        var subscription = await _authClient.PostAsync<Subscription>(url.ToString(), cancellationToken).ConfigureAwait(false);
        if (subscription == null)
        {
            throw new SubscriptionException("Received null response from Strava when attempting to create a new subscription");
        }

        return subscription.Id;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Subscription>> ListAsync(CancellationToken cancellationToken = default)
    {
        EnsureOAuthCredentials();

        var url = new StringBuilder("push_subscriptions");
        url.Append($"?client_id={_options.ClientId}");
        url.Append($"&client_secret={_options.ClientSecret}");

        var subscriptions = await _authClient.GetAsync<List<Subscription>>(url.ToString(), cancellationToken).ConfigureAwait(false);
        if (subscriptions == null)
        {
            throw new SubscriptionException("Received null response from Strava when listing subscriptions");
        }

        return subscriptions;
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        EnsureOAuthCredentials();

        var url = new StringBuilder($"push_subscriptions/{id}");
        url.Append($"?client_id={_options.ClientId}");
        url.Append($"&client_secret={_options.ClientSecret}");

        await _authClient.DeleteAsync(url.ToString(), cancellationToken).ConfigureAwait(false);
    }

    private void EnsureOAuthCredentials()
    {
        if (!_options.HasOAuthCredentials)
        {
            throw new InvalidOperationException(
                "Subscription operations require ClientId and ClientSecret to be configured.");
        }
    }
}
