using AuditKit.Core.Abstractions;
using AuditKit.Core.Enums;
using AuditKit.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace AuditKit.Sample.API.Controllers;

/// <summary>
/// Verifies audit storage during local development.
/// </summary>
[ApiController]
[Route("api/audit-test")]
public class AuditTestController : ControllerBase
{
    private readonly IAuditLogStore _auditLogStore;
    private readonly IApiLogStore _apiLogStore;
    private readonly IWebHostEnvironment _environment;

    public AuditTestController(
        IAuditLogStore auditLogStore,
        IApiLogStore apiLogStore,
        IWebHostEnvironment environment)
    {
        _auditLogStore = auditLogStore;
        _apiLogStore = apiLogStore;
        _environment = environment;
    }

    // Creates a sample entity audit log.
    [HttpPost("audit-log")]
    public async Task<IActionResult> CreateAuditLog(
        CancellationToken cancellationToken)
    {
        if (!_environment.IsDevelopment())
            return NotFound();

        var log = new AuditLog
        {
            EntityName = "Product",
            TableName = "Products",
            EntityId = "1",
            Operation = AuditOperation.Update,

            OldValues = """
                {"name":"Laptop","price":50000}
                """,

            NewValues = """
                {"name":"Laptop","price":45000}
                """,

            ChangedProperties = """
                ["Price"]
                """,

            UserId = "101",
            ApplicationName = "AuditKit.Sample.API"
        };

        await _auditLogStore.SaveAsync(
            log, cancellationToken);

        return Ok(log);
    }

    // Creates a sample API request log.
    [HttpPost("api-log")]
    public async Task<IActionResult> CreateApiLog(
        CancellationToken cancellationToken)
    {
        if (!_environment.IsDevelopment())
            return NotFound();

        var log = new ApiLog
        {
            Method = "GET",
            Path = "/api/products",
            StatusCode = 200,
            DurationMs = 125,
            IsSuccess = true,
            UserId = "101",
            ApplicationName = "AuditKit.Sample.API"
        };

        await _apiLogStore.SaveAsync(
            log, cancellationToken);

        return Ok(log);
    }
}