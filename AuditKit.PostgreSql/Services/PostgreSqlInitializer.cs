using AuditKit.PostgreSql.Abstractions;
using AuditKit.PostgreSql.Options;
using Microsoft.Extensions.Options;
using Npgsql;

namespace AuditKit.PostgreSql.Services;

/// <summary>
/// Creates the required PostgreSQL audit tables.
/// </summary>
public sealed class PostgreSqlInitializer
{
    private readonly IPostgreSqlConnectionFactory
        _connectionFactory;

    private readonly PostgreSqlOptions _options;

    public PostgreSqlInitializer(
        IPostgreSqlConnectionFactory connectionFactory,
        IOptions<PostgreSqlOptions> options)
    {
        _connectionFactory = connectionFactory;
        _options = options.Value;
    }

    // Runs the embedded database setup script.
    public async Task InitializeAsync(
        CancellationToken cancellationToken = default)
    {
        var assembly =
            typeof(PostgreSqlInitializer).Assembly;

        const string resourceName =
            "AuditKit.PostgreSql.Scripts.Initialize.sql";

        using var stream =
            assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException(
                "PostgreSQL initialization script was not found.");

        using var reader = new StreamReader(stream);

        var script = await reader.ReadToEndAsync(
            cancellationToken);

        await using var connection =
            _connectionFactory.CreateConnection();

        await connection.OpenAsync(cancellationToken);

        // Run schema changes in one transaction.
        await using var transaction =
            await connection.BeginTransactionAsync(
                cancellationToken);

        await using var command = new NpgsqlCommand(
            script,
            connection,
            transaction);

        command.CommandTimeout = _options.CommandTimeout;

        await command.ExecuteNonQueryAsync(
            cancellationToken);

        await transaction.CommitAsync(
            cancellationToken);
    }
}