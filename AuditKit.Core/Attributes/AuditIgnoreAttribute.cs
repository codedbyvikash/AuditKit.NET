namespace AuditKit.Core.Attributes;

/// <summary>
/// Excludes an entity or property from audit logging.
/// </summary>
[AttributeUsage(
    AttributeTargets.Class | AttributeTargets.Property,
    Inherited = true,
    AllowMultiple = false)]
public sealed class AuditIgnoreAttribute : Attribute
{
}