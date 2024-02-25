namespace StravaSDK.Configuration;

public class StravaClientConfiguration : IStravaConfiguration
{
    public string? ClientId { get; set; }
    public string? ClientSecret { get; set; }
    public string? AccessToken { get; set; }
    public string? RedirectUri { get; set; }
    public int? RequestsPerFifteenMinutes { get; set; } = 100;
    public int? RequestsPerDay { get; set; } = 1000;
}