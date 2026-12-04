namespace AuditKit.Core.Abstractions;

/// <summary>
/// Defines methods for converting objects to and from JSON.
/// </summary>
public interface IAuditSerializer
{
    string Serialize<T>(T value);

    T? Deserialize<T>(string json);
}