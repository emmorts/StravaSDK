namespace StravaSDK.Common;

/// <summary>
/// The level of detail Strava returns for an embedded resource.
/// </summary>
public enum ResourceState
{
    /// <summary>
    /// The resource state was not recognized.
    /// </summary>
    Unknown,

    /// <summary>
    /// Only identifiers are returned.
    /// </summary>
    Meta,

    /// <summary>
    /// The summary representation is returned.
    /// </summary>
    Summary,

    /// <summary>
    /// The detailed representation is returned, including fields visible only to the token owner.
    /// </summary>
    Detailed
}