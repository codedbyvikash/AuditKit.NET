using AuditKit.AspNetCore.Providers;
using AuditKit.Core.Abstractions;
using AuditKit.Core.Options;
using AuditKit.Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AuditKit.AspNetCore.Extensions;

/// <summary>
/// Registers ASP.NET Core audit services.
/// </summary>
public static class ServiceCollectionExtensions
{
    // Adds HTTP request and response logging.
    public static IServiceCollection AddAuditKitAspNetCore(
        this IServiceCollection services,
        Action<AuditKitOptions>? configure = null)
    {
        services.AddOptions<AuditKitOptions>()
            .Validate(
                options =>
                    options.ApiLog.MaxRequestBodySize >= 0
                    && options.ApiLog.MaxRequestBodySize <= 1048576,
                "Request capture size must be between 0 and 1 MB.")
            .Validate(
                options =>
                    options.ApiLog.MaxResponseBodySize >= 0
                    && options.ApiLog.MaxResponseBodySize <= 1048576,
                "Response capture size must be between 0 and 1 MB.")
            .ValidateOnStart();

        if (configure != null)
        {
            services.Configure(configure);
        }

        services.AddHttpContextAccessor();

        services.AddLogging();

        services.TryAddSingleton<
            IAuditSerializer,
            AuditSerializer>();

        // Replace the default context provider with HTTP context.
        services.Replace(
            ServiceDescriptor.Scoped<
                IAuditContextProvider,
                HttpAuditContextProvider>());

        return services;
    }
}