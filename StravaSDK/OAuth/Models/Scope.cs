namespace StravaSDK.OAuth.Models;

/// <summary>
/// Specifies the Strava authorization scopes requested during the OAuth flow.
/// </summary>
/// <remarks>
/// Flags may be combined to request multiple scopes in a single authorization request.
/// </remarks>
[Flags]
public enum Scope
{
    /// <summary>
    /// Requests the <c>read</c> scope: read access to public data such as public segments, routes,
    /// profiles, and activities.
    /// </summary>
    Read = 1,

    /// <summary>
    /// Requests the <c>read_all</c> scope: access to private data in addition to public data.
    /// </summary>
    ReadAll = 2,

    /// <summary>
    /// Requests the <c>profile:read_all</c> scope: read access to the athlete's full profile data.
    /// </summary>
    ProfileReadAll = 4,

    /// <summary>
    /// Requests the <c>profile:write</c> scope: write access to the athlete's profile data.
    /// </summary>
    ProfileWrite = 8,

    /// <summary>
    /// Requests the <c>activity:read</c> scope: read access to activities visible to everyone or to followers.
    /// </summary>
    ActivityRead = 16,

    /// <summary>
    /// Requests the <c>activity:read_all</c> scope: read access to all of the athlete's activities,
    /// including those marked private.
    /// </summary>
    ActivityReadAll = 32,

    /// <summary>
    /// Requests the <c>activity:write</c> scope: create, edit, and delete access to activities and uploads.
    /// </summary>
    ActivityWrite = 64
}
