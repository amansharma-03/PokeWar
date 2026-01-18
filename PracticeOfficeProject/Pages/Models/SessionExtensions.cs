using Microsoft.AspNetCore.Http;
using System.Text.Json;

public static class SessionExtensions
{
    private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = false,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.Never,
        IncludeFields = true
    };

    public static void SetObject(this ISession session, string key, object value)
    {
        var json = JsonSerializer.Serialize(value, _options);
        session.SetString(key, json);

        // Debug
        System.Diagnostics.Debug.WriteLine($"SESSION SET - Key: {key}, Value: {json}");
    }

    public static T GetObject<T>(this ISession session, string key)
    {
        var value = session.GetString(key);

        // Debug
        System.Diagnostics.Debug.WriteLine($"SESSION GET - Key: {key}, Value: {value ?? "NULL"}");

        if (string.IsNullOrEmpty(value))
            return default;

        try
        {
            return JsonSerializer.Deserialize<T>(value, _options);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SESSION DESERIALIZE ERROR - Key: {key}, Error: {ex.Message}");
            return default;
        }
    }
}