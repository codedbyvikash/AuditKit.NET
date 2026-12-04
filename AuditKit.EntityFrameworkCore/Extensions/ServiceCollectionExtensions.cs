using AuditKit.Core.Abstractions;
using AuditKit.Core.Options;
using AuditKit.Core.Services;
using AuditKit.EntityFrameworkCore.Interceptors;
using AuditKit.EntityFrameworkCore.Providers;
using AuditKit.EntityFrameworkCore.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AuditKit.EntityFrameworkCore.Extensions;

/// <summary>
/// Registers EF Core audit services.
/// </summary>
public static class ServiceCollectionExtensions
{
    // Adds automatic entity audit logging.
    public static IServiceCollection AddAuditKitEntityFrameworkCore(
        this IServiceCollection services,
        Action<AuditKitOptions>? configure = null)
    {
        services.AddOptions<AuditKitOptions>();

        if (configure != null)
        {
            services.Configure(configure);
        }

        services.AddLogging();

        services.TryAddSingleton<
            IAuditSerializer,
            AuditSerializer>();

        services.TryAddScoped<
            IAuditContextProvider,
            DefaultAuditContextProvider>();

        services.TryAddScoped<AuditEntryBuilder>();

        services.TryAddScoped<AuditSaveChangesInterceptor>();

        return services;
    }
}