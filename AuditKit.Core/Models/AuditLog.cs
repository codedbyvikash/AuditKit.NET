using AuditKit.Core.Enums;

namespace AuditKit.Core.Models;

/// <summary>
/// Stores information about an entity change.
/// </summary>
public class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string EntityName { get; set; } = string.Empty;

    public string? TableName { get; set; }

    public string? SchemaName { get; set; }

    public string? EntityId { get; set; }

    public AuditOperation Operation { get; set; }

    // Entity values before the change.
    public string? OldValues { get; set; }

    // Entity values after the change.
    public string? NewValues { get; set; }

    public string? ChangedProperties { get; set; }

    public string? UserId { get; set; }

    public string? UserName { get; set; }

    public string? TenantId { get; set; }

    public string? CorrelationId { get; set; }

    public string? IpAddress { get; set; }

    public string? ApplicationName { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
        = DateTimeOffset.UtcNow;
}