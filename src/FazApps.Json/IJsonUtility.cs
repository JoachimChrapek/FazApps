namespace FazApps.Json;

public interface IJsonUtility
{
    public string Serialize(object obj);
    public T? Deserialize<T>(string json);
}