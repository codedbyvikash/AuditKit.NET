using AuditKit.Core.Enums;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace AuditKit.EntityFrameworkCore.Models;

/// <summary>
/// Holds entity changes before they are saved.
/// </summary>
internal sealed class PendingAuditEntry
{
    public EntityEntry Entry { get; }

    public AuditOperation Operation { get; set; }

    public string EntityName { get; set; } = string.Empty;

    public string? TableName { get; set; }

    public string? SchemaName { get; set; }

    public Dictionary<string, object?> KeyValues { get; }
        = new();

    public Dictionary<string, object?> OldValues { get; }
        = new();

    public Dictionary<string, object?> NewValues { get; }
        = new();

    public HashSet<string> ChangedProperties { get; }
        = new();

    // Properties that receive values from the database.
    public HashSet<string> GeneratedProperties { get; }
        = new();

    public PendingAuditEntry(EntityEntry entry)
    {
        Entry = entry;
    }
}