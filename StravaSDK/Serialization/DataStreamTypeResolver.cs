using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using StravaSDK.Activities.Models;

namespace StravaSDK.Serialization;

public class DataStreamTypeResolver : DefaultJsonTypeInfoResolver
{
    public override JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options)
    {
        // Check if the type is a generic list or collection and the generic argument implements IDataStream
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>) &&
            typeof(IDataStream).IsAssignableFrom(type.GetGenericArguments()[0]))
        {
            var elementType = type.GetGenericArguments()[0];
            var listTypeInfo = base.GetTypeInfo(type, options);
            var elementTypeInfo = base.GetTypeInfo(elementType, options);

            // Apply polymorphism options to the element type info
            ConfigurePolymorphismOptions(elementTypeInfo);

            // Since System.Text.Json does not natively support polymorphism, especially for list items,
            // you might need to create a custom converter for lists of IDataStream and register it in JsonSerializerOptions.
            // However, the modification shown here is a conceptual direction and might not be directly applicable.
            return listTypeInfo;
        }

        var typeInfo = base.GetTypeInfo(type, options);
        if (typeof(IDataStream).IsAssignableFrom(type))
        {
            ConfigurePolymorphismOptions(typeInfo);
        }

        return typeInfo;
    }

    private void ConfigurePolymorphismOptions(JsonTypeInfo typeInfo)
    {
        typeInfo.PolymorphismOptions = new JsonPolymorphismOptions
        {
            TypeDiscriminatorPropertyName = "type",
            IgnoreUnrecognizedTypeDiscriminators = true,
            UnknownDerivedTypeHandling = JsonUnknownDerivedTypeHandling.FailSerialization,
            DerivedTypes =
            {
                new JsonDerivedType(typeof(AltitudeStream), "altitude"),
                new JsonDerivedType(typeof(CadenceStream), "cadence"),
                new JsonDerivedType(typeof(DistanceStream), "distance"),
                new JsonDerivedType(typeof(HeartRateStream), "heartrate"),
                new JsonDerivedType(typeof(LatLngStream), "latlng"),
                new JsonDerivedType(typeof(MovingStream), "moving"),
                new JsonDerivedType(typeof(PowerStream), "watts"),
                new JsonDerivedType(typeof(SmoothGradeStream), "grade_smooth"),
                new JsonDerivedType(typeof(SmoothVelocityStream), "velocity_smooth"),
                new JsonDerivedType(typeof(TemperatureStream), "temp"),
                new JsonDerivedType(typeof(TimeStream), "time")
            }
        };
    }
}