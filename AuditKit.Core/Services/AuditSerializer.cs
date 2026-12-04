using System.Text.Json;
using System.Text.Json.Serialization;
using AuditKit.Core.Abstractions;

namespace AuditKit.Core.Services;

/// <summary>
/// Converts audit data between objects and JSON.
/// </summary>
public sealed class AuditSerializer : IAuditSerializer
{
    private readonly JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        WriteIndented = false,
        Converters =
        {
            new JsonStringEnumConverter()
        }
    };

    // Converts an object into JSON.
    public string Serialize<T>(T value)
    {
        return JsonSerializer.Serialize(value, _options);
    }

    // Converts JSON back into an object.
    public T? Deserialize<T>(string json)
    {
        return JsonSerializer.Deserialize<T>(json, _options);
    }
}