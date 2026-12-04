using AuditKit.AspNetCore.Constants;
using Microsoft.AspNetCore.Http;

namespace AuditKit.AspNetCore.Middleware;

/// <summary>
/// Adds a correlation ID to each HTTP request.
/// </summary>
public sealed class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    // Reads or creates a correlation ID.
    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = context.Request.Headers[
            AuditKitConstants.CorrelationIdHeader]
            .FirstOrDefault();

        // Replace missing or invalid correlation IDs.
        if (!IsValid(correlationId))
        {
            correlationId = Guid.NewGuid().ToString("N");
        }

        context.Items[AuditKitConstants.CorrelationIdKey] =
            correlationId;

        // Return the correlation ID to the client.
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[
                AuditKitConstants.CorrelationIdHeader] =
                    correlationId!;

            return Task.CompletedTask;
        });

        await _next(context);
    }

    // Allows only short and safe correlation IDs.
    private static bool IsValid(string? value)
    {
        return !string.IsNullOrWhiteSpace(value)
            && value.Length <= 128
            && value.All(character =>
                char.IsAsciiLetterOrDigit(character)
                || character == '-'
                || character == '_'
                || character == '.');
    }
}