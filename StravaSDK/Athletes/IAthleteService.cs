using StravaSDK.Athletes.Models;

namespace StravaSDK.Athletes;

public interface IAthleteService : IStravaService<AthleteService>
{
    /// <summary>
    /// Returns the currently authenticated athlete. Tokens with profile:read_all scope will receive a detailed athlete representation; all others will receive a summary representation.
    /// </summary>
    /// <returns>Currently authenticated athlete.</returns>
    Task<DetailedAthlete?> GetAuthenticatedAthlete(CancellationToken cancellationToken);
}