using AuditKit.Core.Abstractions;
using AuditKit.SqlServer.Abstractions;
using AuditKit.SqlServer.Options;
using AuditKit.SqlServer.Repositories;
using AuditKit.SqlServer.Services;
using Microsoft.Extensions.DependencyInjection;


namespace AuditKit.SqlServer.Extensions;

/// <summary>
/// Registers SQL Server storage services.
/// </summary>
public static class ServiceCollectionExtensions
{
    // Adds SQL Server as the audit storage provider.
    public static IServiceCollection AddAuditKitSqlServer(
        this IServiceCollection services,
        Action<SqlServerOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        services.AddOptions<SqlServerOptions>()
            .Configure(configure)
            .Validate(
                options => !string.IsNullOrWhiteSpace(
                    options.ConnectionString),
                "SQL Server connection string is required.")
            .Validate(
                options => options.CommandTimeout > 0,
                "Command timeout must be greater than zero.");

        services.AddSingleton<
            ISqlConnectionFactory,
            SqlConnectionFactory>();

        services.AddScoped<
            IAuditLogStore,
            SqlServerAuditLogStore>();

        services.AddScoped<
            IApiLogStore,
            SqlServerApiLogStore>();

        services.AddScoped<SqlServerInitializer>();

        return services;
    }

    // Creates the audit database tables.
    public static async Task InitializeAuditKitSqlServerAsync(
        this IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        using var scope = services.CreateScope();

        var initializer = scope.ServiceProvider
            .GetRequiredService<SqlServerInitializer>();

        await initializer.InitializeAsync(cancellationToken);
    }
}