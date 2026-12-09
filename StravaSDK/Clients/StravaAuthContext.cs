namespace StravaSDK.Clients;

/// <summary>
/// Per-client authentication binding used to create lightweight derived <see cref="StravaHttpClient"/> instances
/// without mutating shared transport state.
/// </summary>
internal readonly record struct StravaAuthContext(string? ExplicitAccessToken = null, string? TokenKey = null);
