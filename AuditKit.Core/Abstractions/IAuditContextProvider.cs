using AuditKit.Core.Models;

namespace AuditKit.Core.Abstractions;

/// <summary>
/// Provides the current user and application context.
/// </summary>
public interface IAuditContextProvider
{
    AuditContext GetContext();
}