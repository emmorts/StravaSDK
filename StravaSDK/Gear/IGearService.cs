using StravaSDK.Gear.Models;

namespace StravaSDK.Gear;

/// <summary>
/// Service for retrieving gear.
/// </summary>
public interface IGearService
{
    /// <summary>
    /// Returns the gear with the given identifier.
    /// </summary>
    /// <param name="id">The identifier of the gear.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The detailed gear representation.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="id"/> is <see langword="null"/>, empty, or whitespace.</exception>
    Task<DetailedGear> GetAsync(string id, CancellationToken cancellationToken = default);
}
