using AuditKit.Core.Attributes;

namespace AuditKit.Sample.API.Entities;

/// <summary>
/// Represents a product used to verify audit logging.
/// </summary>
public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Quantity { get; set; }

    // This value will be masked in audit logs.
    [AuditSensitive]
    public string? InternalCode { get; set; }

    // This property will not appear in audit logs.
    [AuditIgnore]
    public DateTime UpdatedAt { get; set; }
        = DateTime.UtcNow;
}