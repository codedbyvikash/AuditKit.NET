using AuditKit.Core.Models;

namespace AuditKit.Core.Abstractions;

/// <summary>
/// Defines methods for storing audit logs.
/// </summary>
public interface IAuditLogStore
{
    Task SaveAsync(
        AuditLog log,
        CancellationToken cancellationToken = default);

    Task SaveRangeAsync(
        IEnumerable<AuditLog> logs,
        CancellationToken cancellationToken = default);
}