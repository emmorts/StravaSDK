using StravaSDK.Activities;
using StravaSDK.Athletes;

namespace StravaSDK;

public interface IStravaClient
{
    IActivityService Activities { get; }
    IAthleteService Athletes { get; }
}