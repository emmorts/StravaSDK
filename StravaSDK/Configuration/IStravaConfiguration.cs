namespace StravaSDK.Configuration;

public interface IStravaConfiguration
{
    string? ClientId { get; set; }
    string? ClientSecret { get; set; }
    string? AccessToken { get; set; }
    string? RedirectUri { get; set; }
    int? RequestsPerFifteenMinutes { get; set; }
    int? RequestsPerDay { get; set; }
}