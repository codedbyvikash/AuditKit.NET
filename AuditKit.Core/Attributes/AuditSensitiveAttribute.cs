namespace AuditKit.Core.Attributes;

/// <summary>
/// Marks a property that must be masked in audit logs.
/// </summary>
[AttributeUsage(
    AttributeTargets.Property,
    Inherited = true,
    AllowMultiple = false)]
public sealed class AuditSensitiveAttribute : Attribute
{
}