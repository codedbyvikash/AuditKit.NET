using System.Reflection;
using AuditKit.Core.Attributes;
using AuditKit.Core.Options;

namespace AuditKit.Core.Helpers;

/// <summary>
/// Identifies ignored properties and masks sensitive values.
/// </summary>
public static class SensitiveDataHelper
{
    // Checks whether an entity should be ignored.
    public static bool IsIgnored(Type entityType)
    {
        return entityType.IsDefined(
            typeof(AuditIgnoreAttribute),
            inherit: true);
    }

    // Checks whether a property should be ignored.
    public static bool IsIgnored(PropertyInfo property)
    {
        return property.IsDefined(
            typeof(AuditIgnoreAttribute),
            inherit: true);
    }

    // Checks whether a field contains sensitive data.
    public static bool IsSensitive(
        string fieldName,
        AuditKitOptions options)
    {
        return options.SensitiveFields.Any(field =>
            string.Equals(
                field,
                fieldName,
                StringComparison.OrdinalIgnoreCase));
    }

    // Checks both the property name and its attributes.
    public static bool IsSensitive(
        PropertyInfo property,
        AuditKitOptions options)
    {
        return property.IsDefined(
                   typeof(AuditSensitiveAttribute),
                   inherit: true)
               || IsSensitive(property.Name, options);
    }

    // Returns a masked value for sensitive fields.
    public static object? MaskValue(
        string fieldName,
        object? value,
        AuditKitOptions options)
    {
        return IsSensitive(fieldName, options)
            ? options.MaskValue
            : value;
    }

    // Masks a property using its name and attributes.
    public static object? MaskValue(
        PropertyInfo property,
        object? value,
        AuditKitOptions options)
    {
        return IsSensitive(property, options)
            ? options.MaskValue
            : value;
    }
}