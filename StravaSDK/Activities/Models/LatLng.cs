namespace StravaSDK.Activities.Models;

/// <summary>
/// A latitude/longitude coordinate pair from a Strava latlng stream.
/// </summary>
/// <param name="Latitude">The latitude in decimal degrees.</param>
/// <param name="Longitude">The longitude in decimal degrees.</param>
public readonly record struct LatLng(decimal Latitude, decimal Longitude);
