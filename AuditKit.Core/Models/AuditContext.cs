namespace AuditKit.Core.Models;

/// <summary>
/// Holds user and application information for logging.
/// </summary>
public class AuditContext
{
    public string? UserId { get; set; }

    public string? UserName { get; set; }

    public string? TenantId { get; set; }

    public string? IpAddress { get; set; }

    public string? CorrelationId { get; set; }

    public string? ApplicationName { get; set; }
}