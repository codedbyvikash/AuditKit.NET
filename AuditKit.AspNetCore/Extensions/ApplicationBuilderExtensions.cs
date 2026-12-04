using AuditKit.AspNetCore.Middleware;
using Microsoft.AspNetCore.Builder;

namespace AuditKit.AspNetCore.Extensions;

/// <summary>
/// Adds AuditKit middleware to the HTTP pipeline.
/// </summary>
public static class ApplicationBuilderExtensions
{
    // Adds correlation ID and API logging middleware.
    public static IApplicationBuilder UseAuditKit(
        this IApplicationBuilder app)
    {
        app.UseMiddleware<CorrelationIdMiddleware>();

        app.UseMiddleware<ApiLoggingMiddleware>();

        return app;
    }
}