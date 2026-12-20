using System.Text.Json;
using System.Text.Json.Serialization;

namespace FazApps.Json;

public static class JsonUtilityOptions
{
    public static JsonSerializerOptions SerializerOptions => new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters =
        {
            new JsonStringEnumConverter()
        },
        WriteIndented = true,
    };

    public static void SetSerializerOptions(this JsonSerializerOptions options)
    {
        options.PropertyNamingPolicy = SerializerOptions.PropertyNamingPolicy;

        foreach (var converter in SerializerOptions.Converters)
        {
            options.Converters.Add(converter);
        }

        options.WriteIndented = SerializerOptions.WriteIndented;
    }
}