using System.Data;
using AuditKit.Core.Abstractions;
using AuditKit.Core.Models;
using AuditKit.SqlServer.Abstractions;
using AuditKit.SqlServer.Options;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace AuditKit.SqlServer.Repositories;

/// <summary>
/// Stores entity audit logs in SQL Server.
/// </summary>
public sealed class SqlServerAuditLogStore : IAuditLogStore
{
    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly SqlServerOptions _options;

    private const string InsertQuery = """
        INSERT INTO audit.AuditLogs
        (
            Id, EntityName, TableName, SchemaName,
            EntityId, Operation, OldValues, NewValues,
            ChangedProperties, UserId, UserName, TenantId,
            CorrelationId, IpAddress, ApplicationName,
            CreatedAt
        )
        VALUES
        (
            @Id, @EntityName, @TableName, @SchemaName,
            @EntityId, @Operation, @OldValues, @NewValues,
            @ChangedProperties, @UserId, @UserName, @TenantId,
            @CorrelationId, @IpAddress, @ApplicationName,
            @CreatedAt
        );
        """;

    public SqlServerAuditLogStore(
        ISqlConnectionFactory connectionFactory,
        IOptions<SqlServerOptions> options)
    {
        _connectionFactory = connectionFactory;
        _options = options.Value;
    }

    // Saves a single audit log.
    public Task SaveAsync(
        AuditLog log,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(log);

        return SaveRangeAsync(
            new[] { log },
            cancellationToken);
    }

    // Saves multiple audit logs in one transaction.
    public async Task SaveRangeAsync(
        IEnumerable<AuditLog> logs,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(logs);

        var entries = logs.ToList();

        if (entries.Count == 0)
            return;

        await using var connection =
            _connectionFactory.CreateConnection();

        await connection.OpenAsync(cancellationToken);

        await using var transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(
                cancellationToken);

        foreach (var log in entries)
        {
            await using var command = new SqlCommand(
                InsertQuery,
                connection,
                transaction);

            command.CommandTimeout = _options.CommandTimeout;

            AddParameters(command, log);

            await command.ExecuteNonQueryAsync(
                cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    // Adds safe SQL parameters for the audit log.
    private static void AddParameters(
        SqlCommand command,
        AuditLog log)
    {
        command.Parameters.Add(
            "@Id", SqlDbType.UniqueIdentifier).Value = log.Id;

        AddString(command, "@EntityName", log.EntityName, 256);
        AddString(command, "@TableName", log.TableName, 256);
        AddString(command, "@SchemaName", log.SchemaName, 128);
        AddString(command, "@EntityId", log.EntityId);

        command.Parameters.Add(
            "@Operation", SqlDbType.Int).Value =
                (int)log.Operation;

        AddString(command, "@OldValues", log.OldValues);
        AddString(command, "@NewValues", log.NewValues);
        AddString(command, "@ChangedProperties",
            log.ChangedProperties);

        AddString(command, "@UserId", log.UserId, 256);
        AddString(command, "@UserName", log.UserName, 256);
        AddString(command, "@TenantId", log.TenantId, 256);
        AddString(command, "@CorrelationId",
            log.CorrelationId, 256);

        AddString(command, "@IpAddress", log.IpAddress, 64);
        AddString(command, "@ApplicationName",
            log.ApplicationName, 256);

        command.Parameters.Add(
            "@CreatedAt", SqlDbType.DateTimeOffset).Value =
                log.CreatedAt;
    }

    // Converts null values into database null values.
    private static void AddString(
        SqlCommand command,
        string name,
        string? value,
        int size = -1)
    {
        if (size > 0 && value?.Length > size)
        {
            throw new ArgumentException(
                $"Value for {name} exceeds {size} characters.");
        }

        command.Parameters.Add(
            name, SqlDbType.NVarChar, size).Value =
                (object?)value ?? DBNull.Value;
    }
}