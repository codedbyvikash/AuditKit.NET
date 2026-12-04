using AuditKit.Core.Abstractions;
using AuditKit.Core.Models;
using AuditKit.Core.Options;
using Microsoft.Extensions.Options;

namespace AuditKit.EntityFrameworkCore.Providers;

/// <summary>
/// Provides basic context when no user provider exists.
/// </summary>
public sealed class DefaultAuditContextProvider
    : IAuditContextProvider
{
    private readonly AuditKitOptions _options;

    public DefaultAuditContextProvider(
        IOptions<AuditKitOptions> options)
    {
        _options = options.Value;
    }

    // Returns the default application context.
    public AuditContext GetContext()
    {
        return new AuditContext
        {
            ApplicationName = _options.ApplicationName
        };
    }
}