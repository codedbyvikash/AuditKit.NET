using System.Security.Claims;
using AuditKit.AspNetCore.Constants;
using Microsoft.AspNetCore.Http;

namespace AuditKit.AspNetCore.Helpers;

/// <summary>
/// Reads common information from the HTTP context.
/// </summary>
public static class HttpContextHelper
{
    // Returns the authenticated user's ID.
    public static string? GetUserId(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated != true)
            return null;

        return context.User.FindFirstValue(
                   ClaimTypes.NameIdentifier)
               ?? context.User.FindFirstValue("sub")
               ?? context.User.FindFirstValue("userId");
    }

    // Returns the authenticated user's name.
    public static string? GetUserName(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated != true)
            return null;

        return context.User.Identity.Name
               ?? context.User.FindFirstValue("name")
               ?? context.User.FindFirstValue(
                   "preferred_username");
    }

    // Returns the tenant ID from authenticated claims.
    public static string? GetTenantId(HttpContext context)
    {
        if (context.User.Identity?.IsAuthenticated != true)
            return null;

        return context.User.FindFirstValue("tenantId")
               ?? context.User.FindFirstValue("tenant_id");
    }

    // Returns the client's IP address.
    public static string? GetIpAddress(HttpContext context)
    {
        return context.Connection.RemoteIpAddress?.ToString();
    }

    // Returns the current request correlation ID.
    public static string GetCorrelationId(HttpContext context)
    {
        if (context.Items.TryGetValue(
            AuditKitConstants.CorrelationIdKey,
            out var value))
        {
            return value?.ToString()
                   ?? context.TraceIdentifier;
        }

        return context.TraceIdentifier;
    }
}