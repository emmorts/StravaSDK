namespace StravaSDK.Common;

/// <summary>
/// A geographic point in decimal degrees.
/// </summary>
/// <param name="Latitude">The latitude in decimal degrees.</param>
/// <param name="Longitude">The longitude in decimal degrees.</param>
public record Coordinates(decimal Latitude, decimal Longitude);