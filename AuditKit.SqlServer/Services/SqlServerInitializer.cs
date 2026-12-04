using AuditKit.SqlServer.Abstractions;
using AuditKit.SqlServer.Options;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace AuditKit.SqlServer.Services;

/// <summary>
/// Creates the required audit database tables.
/// </summary>
public sealed class SqlServerInitializer
{
    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly SqlServerOptions _options;

    public SqlServerInitializer(
        ISqlConnectionFactory connectionFactory,
        IOptions<SqlServerOptions> options)
    {
        _connectionFactory = connectionFactory;
        _options = options.Value;
    }

    // Runs the embedded database setup script.
    public async Task InitializeAsync(
        CancellationToken cancellationToken = default)
    {
        var assembly = typeof(SqlServerInitializer).Assembly;

        const string resourceName =
            "AuditKit.SqlServer.Scripts.Initialize.sql";

        using var stream =
            assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException(
                "SQL initialization script was not found.");

        using var reader = new StreamReader(stream);

        var script = await reader.ReadToEndAsync(
            cancellationToken);

        await using var connection =
            _connectionFactory.CreateConnection();

        await connection.OpenAsync(cancellationToken);

        // Run all schema changes in one transaction.
        await using var transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(
                cancellationToken);

        await using var command = new SqlCommand(
            script,
            connection,
            transaction);

        command.CommandTimeout = _options.CommandTimeout;

        await command.ExecuteNonQueryAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }
}