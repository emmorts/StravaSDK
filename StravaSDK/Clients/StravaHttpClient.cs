using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using Microsoft.Extensions.Logging;
using StravaSDK.Clients.Exceptions;
using StravaSDK.Common;

namespace StravaSDK.Clients;

public sealed class StravaHttpClient(HttpClient httpClient, ILogger<StravaHttpClient> logger) : IStravaHttpClient
{
    private const string ApiBaseUrl = "https://www.strava.com/api/v3/";

    private readonly JsonSerializerOptions _jsonSerializerOptions = GetJsonSerializerOptions();
    private RateLimiter? _shortTermRateLimiter;
    private RateLimiter? _longTermRateLimiter;

    private string _temporaryAccessToken = string.Empty;

    public void SetAccessToken(string accessToken)
    {
        SetAuthorization(accessToken, false);
    }
    
    public void SetAccessTokenForNextRequest(string accessToken)
    {
        SetAuthorization(accessToken, true);
    }

    public void AddRateLimiter(int requestsPerFifteenMinutes, int requestsPerDay)
    {
        _shortTermRateLimiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
        {
            Window = TimeSpan.FromMinutes(15),
            PermitLimit = requestsPerFifteenMinutes,
            QueueLimit = requestsPerDay
        });
        
        _longTermRateLimiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
        {
            Window = TimeSpan.FromDays(1),
            PermitLimit = requestsPerDay,
            QueueLimit = 0
        });
    }

    public async Task<TResult?> GetAsync<TResult>(string path, CancellationToken cancellationToken = default)
    {
        using var response = await InternalGetAsync(GetUrl(path), cancellationToken);
        
        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return default;
        }
        
        return await ReadFromJsonAsyncHelper<TResult>(response.Content, cancellationToken).ConfigureAwait(false);
    }
    
    public Task<HttpResponseMessage> PostAsync(string path, CancellationToken cancellationToken = default)
    {
        return InternalPostAsync(GetUrl(path), (object?)null, cancellationToken);
    }
    
    public Task<HttpResponseMessage> PostAsync<TValue>(string path, TValue? value, CancellationToken cancellationToken = default)
    {
        return InternalPostAsync(GetUrl(path), value, cancellationToken);
    }
    
    public Task<TResult?> PostAsync<TResult>(string path, CancellationToken cancellationToken = default)
    {
        return PostAsync<object, TResult>(path, null, cancellationToken);
    }
    
    public async Task<TResult?> PostAsync<TValue, TResult>(string path, TValue? value, CancellationToken cancellationToken = default)
    {
        using var response = await InternalPostAsync(GetUrl(path), value, cancellationToken);
        
        return await ReadFromJsonAsyncHelper<TResult>(response.Content, cancellationToken);
    }

    public async Task<TResult?> PutAsync<TValue, TResult>(string path, TValue? value, CancellationToken cancellationToken = default)
    {
        using var response = await InternalPutAsync(GetUrl(path), value, cancellationToken);
        
        return await ReadFromJsonAsyncHelper<TResult>(response.Content, cancellationToken);
    }

    public async Task<TResult?> PostAsync<TResult>(string path, HttpContent content, CancellationToken cancellationToken = default)
    {
        using var response = await InternalPostAsync(GetUrl(path), content, cancellationToken);
        
        return await ReadFromJsonAsyncHelper<TResult>(response.Content, cancellationToken);
    }

    public async Task DeleteAsync(string url, CancellationToken cancellationToken = default)
    {
        using var response = await InternalDeleteAsync(GetUrl(url), cancellationToken);
    }

    private async Task<HttpResponseMessage> InternalGetAsync(string url, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("GET {url}", url);
        
        RateLimitLease? shortTermLease = null;
        RateLimitLease? longTermLease = null;
        
        if (_shortTermRateLimiter is not null && _longTermRateLimiter is not null)
        {
            shortTermLease = await _shortTermRateLimiter.AcquireAsync(1, cancellationToken);
            longTermLease = await _longTermRateLimiter.AcquireAsync(1, cancellationToken);

            if (!shortTermLease.IsAcquired || !longTermLease.IsAcquired)
            {
                shortTermLease.Dispose();
                longTermLease.Dispose();
                
                throw new StravaRateLimitExceededException();
            }
        }

        try
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Get, url);

            if (!string.IsNullOrEmpty(_temporaryAccessToken))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _temporaryAccessToken);

                _temporaryAccessToken = string.Empty;
            }

            var response = httpClient.SendAsync(requestMessage, cancellationToken);
            var responseMessage = await response.ConfigureAwait(false);
        
            await ThrowIfFaultAsync(responseMessage, cancellationToken);

            return responseMessage;
        }
        finally
        {
            shortTermLease?.Dispose();
            longTermLease?.Dispose();
        }
    }

    private async Task<HttpResponseMessage> InternalPostAsync<TValue>(string url, TValue? value, CancellationToken cancellationToken)
    {
        logger.LogInformation("POST {url}", url);
        
        RateLimitLease? shortTermLease = null;
        RateLimitLease? longTermLease = null;
        
        if (_shortTermRateLimiter is not null && _longTermRateLimiter is not null)
        {
            shortTermLease = await _shortTermRateLimiter.AcquireAsync(1, cancellationToken);
            longTermLease = await _longTermRateLimiter.AcquireAsync(1, cancellationToken);

            if (!shortTermLease.IsAcquired || !longTermLease.IsAcquired)
            {
                shortTermLease.Dispose();
                longTermLease.Dispose();
                
                throw new StravaRateLimitExceededException();
            }
        }

        try
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = value != null
                    ? JsonContent.Create(value, mediaType: null, _jsonSerializerOptions)
                    : null
            };

            if (!string.IsNullOrEmpty(_temporaryAccessToken))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _temporaryAccessToken);

                _temporaryAccessToken = string.Empty;
            }

            var response = httpClient.SendAsync(requestMessage, cancellationToken);
            var responseMessage = await response.ConfigureAwait(false);

            await ThrowIfFaultAsync(responseMessage, cancellationToken);

            return responseMessage;
        }
        finally
        {
            shortTermLease?.Dispose();
            longTermLease?.Dispose();
        }
    }

    private async Task<HttpResponseMessage> InternalPostAsync(string url, HttpContent content, CancellationToken cancellationToken)
    {
        logger.LogInformation("POST {url}", url);
        
        RateLimitLease? shortTermLease = null;
        RateLimitLease? longTermLease = null;
        
        if (_shortTermRateLimiter is not null && _longTermRateLimiter is not null)
        {
            shortTermLease = await _shortTermRateLimiter.AcquireAsync(1, cancellationToken);
            longTermLease = await _longTermRateLimiter.AcquireAsync(1, cancellationToken);

            if (!shortTermLease.IsAcquired || !longTermLease.IsAcquired)
            {
                shortTermLease.Dispose();
                longTermLease.Dispose();
                
                throw new StravaRateLimitExceededException();
            }
        }

        try
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = content
            };

            if (!string.IsNullOrEmpty(_temporaryAccessToken))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _temporaryAccessToken);

                _temporaryAccessToken = string.Empty;
            }

            var response = httpClient.SendAsync(requestMessage, cancellationToken);
            var responseMessage = await response.ConfigureAwait(false);

            await ThrowIfFaultAsync(responseMessage, cancellationToken);

            return responseMessage;
        }
        finally
        {
            shortTermLease?.Dispose();
            longTermLease?.Dispose();
        }
    }

    private async Task<HttpResponseMessage> InternalPutAsync<TValue>(string url, TValue? value, CancellationToken cancellationToken)
    {
        logger.LogInformation("PUT {url}", url);
        
        RateLimitLease? shortTermLease = null;
        RateLimitLease? longTermLease = null;
        
        if (_shortTermRateLimiter is not null && _longTermRateLimiter is not null)
        {
            shortTermLease = await _shortTermRateLimiter.AcquireAsync(1, cancellationToken);
            longTermLease = await _longTermRateLimiter.AcquireAsync(1, cancellationToken);

            if (!shortTermLease.IsAcquired || !longTermLease.IsAcquired)
            {
                shortTermLease.Dispose();
                longTermLease.Dispose();
                
                throw new StravaRateLimitExceededException();
            }
        }

        try
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Put, url)
            {
                Content = value != null
                    ? JsonContent.Create(value, mediaType: null, _jsonSerializerOptions)
                    : null
            };

            if (!string.IsNullOrEmpty(_temporaryAccessToken))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _temporaryAccessToken);

                _temporaryAccessToken = string.Empty;
            }

            var response = httpClient.SendAsync(requestMessage, cancellationToken);
            var responseMessage = await response.ConfigureAwait(false);

            await ThrowIfFaultAsync(responseMessage, cancellationToken);

            return responseMessage;
        }
        finally
        {
            shortTermLease?.Dispose();
            longTermLease?.Dispose();
        }
    }

    private async Task<HttpResponseMessage> InternalDeleteAsync(string url, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("DELETE {url}", url);
        
        RateLimitLease? shortTermLease = null;
        RateLimitLease? longTermLease = null;
        
        if (_shortTermRateLimiter is not null && _longTermRateLimiter is not null)
        {
            shortTermLease = await _shortTermRateLimiter.AcquireAsync(1, cancellationToken);
            longTermLease = await _longTermRateLimiter.AcquireAsync(1, cancellationToken);

            if (!shortTermLease.IsAcquired || !longTermLease.IsAcquired)
            {
                shortTermLease.Dispose();
                longTermLease.Dispose();
                
                throw new StravaRateLimitExceededException();
            }
        }

        try
        {
            var requestMessage = new HttpRequestMessage(HttpMethod.Delete, url);

            if (!string.IsNullOrEmpty(_temporaryAccessToken))
            {
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _temporaryAccessToken);

                _temporaryAccessToken = string.Empty;
            }

            var response = httpClient.SendAsync(requestMessage, cancellationToken);
            var responseMessage = await response.ConfigureAwait(false);

            await ThrowIfFaultAsync(responseMessage, cancellationToken);

            return responseMessage;
        }
        finally
        {
            shortTermLease?.Dispose();
            longTermLease?.Dispose();
        }
    }
    
    private async Task ThrowIfFaultAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (!response.IsSuccessStatusCode)
        {
            var fault = await ReadFromJsonAsyncHelper<Fault>(response.Content, cancellationToken);
                
            throw new StravaClientException(fault);
        }
    }
    
    private static string GetUrl(string path)
    {
        return path.StartsWith("https://www.strava.com") ? path : $"{ApiBaseUrl}{path}";
    }
    
    private Task<T?> ReadFromJsonAsyncHelper<T>(HttpContent content, CancellationToken cancellationToken)
    {
        return content.ReadFromJsonAsync<T>(_jsonSerializerOptions, cancellationToken);
    }
    
    private static JsonSerializerOptions GetJsonSerializerOptions()
    {
        return new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };
    }
    
    private void SetAuthorization(string accessToken, bool temporary)
    {
        if (temporary)
        {
            _temporaryAccessToken = accessToken;
        }
        else
        {
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);                
        }
    }
}