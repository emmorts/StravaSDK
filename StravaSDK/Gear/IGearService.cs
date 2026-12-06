using StravaSDK.Gear.Models;

namespace StravaSDK.Gear;

/// <summary>
/// Service for retrieving gear.
/// </summary>
public interface IGearService : IStravaService<GearService>
{
    /// <summary>
    /// Returns the gear with the given identifier.
    /// </summary>
    /// <param name="id">The identifier of the gear.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detailed gear representation.</returns>
    Task<DetailedGear?> GetGearAsync(string id, CancellationToken cancellationToken = default);
}
