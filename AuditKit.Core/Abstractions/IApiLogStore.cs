using AuditKit.Core.Models;

namespace AuditKit.Core.Abstractions;

/// <summary>
/// Defines methods for storing API logs.
/// </summary>
public interface IApiLogStore
{
    Task SaveAsync(
        ApiLog log,
        CancellationToken cancellationToken = default);

    Task SaveRangeAsync(
        IEnumerable<ApiLog> logs,
        CancellationToken cancellationToken = default);
}