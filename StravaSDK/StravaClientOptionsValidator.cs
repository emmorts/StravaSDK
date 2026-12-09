using Microsoft.Extensions.Options;
using StravaSDK.Clients;

namespace StravaSDK;

internal sealed class StravaClientOptionsValidator : IValidateOptions<StravaClientOptions>
{
    public ValidateOptionsResult Validate(string? name, StravaClientOptions options)
    {
        if (options is null)
        {
            return ValidateOptionsResult.Fail("StravaClientOptions must not be null.");
        }

        try
        {
            _ = StravaHttpClient.NormalizeApiBaseUrl(options.ApiBaseUrl);
        }
        catch (ArgumentException ex)
        {
            return ValidateOptionsResult.Fail(ex.Message);
        }

        if (options.RateLimit.Enabled)
        {
            if (options.RateLimit.RequestsPerFifteenMinutes <= 0)
            {
                return ValidateOptionsResult.Fail(
                    "RateLimit.RequestsPerFifteenMinutes must be greater than zero when rate limiting is enabled.");
            }

            if (options.RateLimit.RequestsPerDay <= 0)
            {
                return ValidateOptionsResult.Fail(
                    "RateLimit.RequestsPerDay must be greater than zero when rate limiting is enabled.");
            }
        }

        return ValidateOptionsResult.Success;
    }
}
