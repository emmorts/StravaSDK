namespace StravaSDK.OAuth.Models;

[Flags]
public enum Scope
{
    Read = 1,
    ReadAll = 2,
    ProfileReadAll = 4,
    ProfileWrite = 8,
    ActivityRead = 16,
    ActivityReadAll = 32,
    ActivityWrite = 64
}