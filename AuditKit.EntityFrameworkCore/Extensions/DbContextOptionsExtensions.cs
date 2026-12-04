using AuditKit.EntityFrameworkCore.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AuditKit.EntityFrameworkCore.Extensions;

/// <summary>
/// Adds AuditKit to EF Core DbContext options.
/// </summary>
public static class DbContextOptionsExtensions
{
    // Attaches the audit interceptor to a DbContext.
    public static DbContextOptionsBuilder UseAuditKit(
        this DbContextOptionsBuilder builder,
        IServiceProvider serviceProvider)
    {
        var interceptor = serviceProvider
            .GetRequiredService<AuditSaveChangesInterceptor>();

        builder.AddInterceptors(interceptor);

        return builder;
    }
}