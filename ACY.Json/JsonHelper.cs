
using System.Text.Json;

namespace ACY.Json;

public static class JsonHelper
{
    // Nesneyi JSON string'e çevir
    public static string Serialize<T>(T obj)
    {
        return JsonSerializer.Serialize(obj);
    }

    // JSON string'i nesneye çevir
    public static T Deserialize<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json);
    }
}
