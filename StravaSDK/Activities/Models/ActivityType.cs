using System.Text.Json.Serialization;
using StravaSDK.Serialization;

namespace StravaSDK.Activities.Models;

/// <summary>
/// The activity type, corresponding to Strava's legacy <c>type</c> values.
/// Unrecognized values are mapped to <see cref="Unknown"/> by the tolerant enum converter.
/// </summary>
[JsonConverter(typeof(TolerantEnumConverter<ActivityType>))]
public enum ActivityType
{
    /// <summary>An unknown or unrecognized activity type.</summary>
    Unknown,
    /// <summary>Alpine skiing, typically at a ski resort.</summary>
    AlpineSki,
    /// <summary>Backcountry skiing, typically outside a ski resort.</summary>
    BackcountrySki,
    /// <summary>Badminton.</summary>
    Badminton,
    /// <summary>Basketball.</summary>
    Basketball,
    /// <summary>Canoeing.</summary>
    Canoeing,
    /// <summary>Cricket.</summary>
    Cricket,
    /// <summary>CrossFit training.</summary>
    Crossfit,
    /// <summary>Dancing.</summary>
    Dance,
    /// <summary>A ride on an electric bike.</summary>
    EBikeRide,
    /// <summary>An elliptical trainer workout.</summary>
    Elliptical,
    /// <summary>A ride on an electric mountain bike.</summary>
    EMountainBikeRide,
    /// <summary>Golf.</summary>
    Golf,
    /// <summary>A ride on gravel.</summary>
    GravelRide,
    /// <summary>Handcycling.</summary>
    Handcycle,
    /// <summary>High-intensity interval training.</summary>
    HighIntensityIntervalTraining,
    /// <summary>Hiking.</summary>
    Hike,
    /// <summary>Ice skating.</summary>
    IceSkate,
    /// <summary>Inline skating.</summary>
    InlineSkate,
    /// <summary>Kayaking.</summary>
    Kayaking,
    /// <summary>Kitesurfing.</summary>
    Kitesurf,
    /// <summary>Mountain biking.</summary>
    MountainBikeRide,
    /// <summary>Nordic (cross-country) skiing.</summary>
    NordicSki,
    /// <summary>Padel.</summary>
    Padel,
    /// <summary>Physical therapy.</summary>
    PhysicalTherapy,
    /// <summary>Pickleball.</summary>
    Pickleball,
    /// <summary>Pilates.</summary>
    Pilates,
    /// <summary>Racquetball.</summary>
    Racquetball,
    /// <summary>Cycling.</summary>
    Ride,
    /// <summary>Rock climbing.</summary>
    RockClimbing,
    /// <summary>Roller skiing.</summary>
    RollerSki,
    /// <summary>Rowing.</summary>
    Rowing,
    /// <summary>Running.</summary>
    Run,
    /// <summary>Sailing.</summary>
    Sail,
    /// <summary>Skateboarding.</summary>
    Skateboard,
    /// <summary>Snowboarding.</summary>
    Snowboard,
    /// <summary>Snowshoeing.</summary>
    Snowshoe,
    /// <summary>Soccer.</summary>
    Soccer,
    /// <summary>Squash.</summary>
    Squash,
    /// <summary>A stair stepper workout.</summary>
    StairStepper,
    /// <summary>Stand-up paddleboarding.</summary>
    StandUpPaddling,
    /// <summary>Surfing.</summary>
    Surfing,
    /// <summary>Swimming.</summary>
    Swim,
    /// <summary>Table tennis.</summary>
    TableTennis,
    /// <summary>Tennis.</summary>
    Tennis,
    /// <summary>Trail running.</summary>
    TrailRun,
    /// <summary>Velomobile riding.</summary>
    Velomobile,
    /// <summary>A virtual cycling activity.</summary>
    VirtualRide,
    /// <summary>A virtual rowing activity.</summary>
    VirtualRow,
    /// <summary>A virtual running activity.</summary>
    VirtualRun,
    /// <summary>Volleyball.</summary>
    Volleyball,
    /// <summary>Walking.</summary>
    Walk,
    /// <summary>Weight training.</summary>
    WeightTraining,
    /// <summary>Wheelchair activity.</summary>
    Wheelchair,
    /// <summary>Windsurfing.</summary>
    Windsurf,
    /// <summary>A general workout.</summary>
    Workout,
    /// <summary>Yoga.</summary>
    Yoga
}
