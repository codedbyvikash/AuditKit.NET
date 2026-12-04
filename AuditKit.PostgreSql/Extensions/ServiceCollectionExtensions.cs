using AuditKit.Core.Abstractions;
using AuditKit.PostgreSql.Abstractions;
using AuditKit.PostgreSql.Options;
using AuditKit.PostgreSql.Repositories;
using AuditKit.PostgreSql.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace AuditKit.PostgreSql.Extensions;

/// <summary>
/// Registers PostgreSQL audit storage services.
/// </summary>
public static class ServiceCollectionExtensions
{
    // Adds PostgreSQL as the audit storage provider.
    public static IServiceCollection AddAuditKitPostgreSql(
        this IServiceCollection services,
        Action<PostgreSqlOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        services.AddOptions<PostgreSqlOptions>()
            .Configure(configure)
            .Validate(
                options => !string.IsNullOrWhiteSpace(
                    options.ConnectionString),
                "PostgreSQL connection string is required.")
            .Validate(
                options => options.CommandTimeout > 0,
                "Command timeout must be greater than zero.");

        services.AddSingleton<
            IPostgreSqlConnectionFactory,
            PostgreSqlConnectionFactory>();

        services.AddScoped<
            IAuditLogStore,
            PostgreSqlAuditLogStore>();

        services.AddScoped<
            IApiLogStore,
            PostgreSqlApiLogStore>();

        services.AddScoped<PostgreSqlInitializer>();

        return services;
    }

    // Creates the required PostgreSQL audit tables.
    public static async Task InitializeAuditKitPostgreSqlAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();

        var initializer = scope.ServiceProvider
            .GetRequiredService<PostgreSqlInitializer>();

        await initializer.InitializeAsync(
            cancellationToken);
    }
}