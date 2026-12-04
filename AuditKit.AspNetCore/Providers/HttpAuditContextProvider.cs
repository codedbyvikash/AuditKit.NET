using AuditKit.AspNetCore.Helpers;
using AuditKit.Core.Abstractions;
using AuditKit.Core.Models;
using AuditKit.Core.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace AuditKit.AspNetCore.Providers;

/// <summary>
/// Provides audit context from the current HTTP request.
/// </summary>
public sealed class HttpAuditContextProvider
    : IAuditContextProvider
{
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly AuditKitOptions _options;

    public HttpAuditContextProvider(
        IHttpContextAccessor contextAccessor,
        IOptions<AuditKitOptions> options)
    {
        _contextAccessor = contextAccessor;
        _options = options.Value;
    }

    // Returns user and request information.
    public AuditContext GetContext()
    {
        var context = _contextAccessor.HttpContext;

        if (context == null)
        {
            return new AuditContext
            {
                ApplicationName = _options.ApplicationName
            };
        }

        return new AuditContext
        {
            UserId = HttpContextHelper.GetUserId(context),

            UserName = HttpContextHelper.GetUserName(context),

            TenantId = HttpContextHelper.GetTenantId(context),

            IpAddress = HttpContextHelper.GetIpAddress(context),

            CorrelationId =
                HttpContextHelper.GetCorrelationId(context),

            ApplicationName = _options.ApplicationName
        };
    }
}