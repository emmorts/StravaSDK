namespace StravaSDK.Tests;

public class StravaOptions
{
    public const string Path = "Strava";

    public string ClientId { get; set; }
    public string ClientSecret { get; set; }
    public string RedirectUri { get; set; }
    public string AccessToken { get; set; }
    public string RefreshToken { get; set; }
}