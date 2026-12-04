using AuditKit.Core.Enums;

namespace AuditKit.Core.Options;

/// <summary>
/// Controls entity change logging.
/// </summary>
public class AuditLogOptions
{
    public bool Enabled { get; set; } = true;

    public bool CaptureOldValues { get; set; } = true;

    public bool CaptureNewValues { get; set; } = true;

    public bool CaptureChangedProperties { get; set; } = true;

    public bool CaptureUserInformation { get; set; } = true;

    public bool CaptureIpAddress { get; set; } = false;

    // Operations that should be audited.
    public HashSet<AuditOperation> IncludedOperations
    { get; set; } = new()
        {
            AuditOperation.Create,
            AuditOperation.Update,
            AuditOperation.Delete
        };

    // Empty means all eligible entities are included.
    public HashSet<string> IncludedEntities { get; set; }
        = new(StringComparer.OrdinalIgnoreCase);

    public HashSet<string> ExcludedEntities { get; set; }
        = new(StringComparer.OrdinalIgnoreCase)
        {
            "AuditLog",
            "ApiLog"
        };

    public HashSet<string> ExcludedProperties { get; set; }
        = new(StringComparer.OrdinalIgnoreCase);
}