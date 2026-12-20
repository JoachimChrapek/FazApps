using System.Text.Json;

namespace FazApps.Json;

public class JsonUtility : IJsonUtility
{
    private readonly JsonSerializerOptions _serializerOptions;

    public JsonUtility()
    {
        _serializerOptions = JsonUtilityOptions.SerializerOptions;
    }
    
    public string Serialize(object obj)
    {
        return JsonSerializer.Serialize(obj, _serializerOptions);
    }

    public T? Deserialize<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json, _serializerOptions);
    }
}