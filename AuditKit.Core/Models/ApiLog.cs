namespace AuditKit.Core.Models;

/// <summary>
/// Stores information about an HTTP request and response.
/// </summary>
public class ApiLog
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Method { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public string? QueryString { get; set; }

    public string? RequestHeaders { get; set; }

    public string? RequestBody { get; set; }

    public string? ResponseHeaders { get; set; }

    public string? ResponseBody { get; set; }

    public int StatusCode { get; set; }

    // Total request execution time in milliseconds.
    public long DurationMs { get; set; }

    public bool IsSuccess { get; set; }

    public string? ErrorMessage { get; set; }

    public string? UserId { get; set; }

    public string? UserName { get; set; }

    public string? TenantId { get; set; }

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public string? CorrelationId { get; set; }

    public string? ApplicationName { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
        = DateTimeOffset.UtcNow;
}