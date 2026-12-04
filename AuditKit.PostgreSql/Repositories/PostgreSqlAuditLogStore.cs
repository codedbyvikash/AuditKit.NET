using AuditKit.Core.Abstractions;
using AuditKit.Core.Models;
using AuditKit.PostgreSql.Abstractions;
using AuditKit.PostgreSql.Helpers;
using AuditKit.PostgreSql.Options;
using Microsoft.Extensions.Options;
using Npgsql;
using NpgsqlTypes;

namespace AuditKit.PostgreSql.Repositories;

/// <summary>
/// Stores entity audit logs in PostgreSQL.
/// </summary>
public sealed class PostgreSqlAuditLogStore
    : IAuditLogStore
{
    private readonly IPostgreSqlConnectionFactory
        _connectionFactory;

    private readonly PostgreSqlOptions _options;

    private const string InsertQuery = """
        INSERT INTO audit.audit_logs
        (
            id, entity_name, table_name, schema_name,
            entity_id, operation, old_values, new_values,
            changed_properties, user_id, user_name,
            tenant_id, correlation_id, ip_address,
            application_name, created_at
        )
        VALUES
        (
            @Id, @EntityName, @TableName, @SchemaName,
            @EntityId, @Operation, @OldValues, @NewValues,
            @ChangedProperties, @UserId, @UserName,
            @TenantId, @CorrelationId, @IpAddress,
            @ApplicationName, @CreatedAt
        );
        """;

    public PostgreSqlAuditLogStore(
        IPostgreSqlConnectionFactory connectionFactory,
        IOptions<PostgreSqlOptions> options)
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
            await connection.BeginTransactionAsync(
                cancellationToken);

        foreach (var log in entries)
        {
            await using var command = new NpgsqlCommand(
                InsertQuery,
                connection,
                transaction);

            command.CommandTimeout = _options.CommandTimeout;

            AddParameters(command, log);

            await command.ExecuteNonQueryAsync(
                cancellationToken);
        }

        await transaction.CommitAsync(
            cancellationToken);
    }

    // Adds all audit log parameters.
    private static void AddParameters(
        NpgsqlCommand command,
        AuditLog log)
    {
        PostgreSqlParameterHelper.Add(
            command, "@Id", NpgsqlDbType.Uuid, log.Id);

        PostgreSqlParameterHelper.AddString(
            command, "@EntityName", log.EntityName, 256);

        PostgreSqlParameterHelper.AddString(
            command, "@TableName", log.TableName, 256);

        PostgreSqlParameterHelper.AddString(
            command, "@SchemaName", log.SchemaName, 128);

        PostgreSqlParameterHelper.AddString(
            command, "@EntityId", log.EntityId);

        PostgreSqlParameterHelper.Add(
            command, "@Operation",
            NpgsqlDbType.Integer, (int)log.Operation);

        PostgreSqlParameterHelper.AddJson(
            command, "@OldValues", log.OldValues);

        PostgreSqlParameterHelper.AddJson(
            command, "@NewValues", log.NewValues);

        PostgreSqlParameterHelper.AddJson(
            command, "@ChangedProperties",
            log.ChangedProperties);

        PostgreSqlParameterHelper.AddString(
            command, "@UserId", log.UserId, 256);

        PostgreSqlParameterHelper.AddString(
            command, "@UserName", log.UserName, 256);

        PostgreSqlParameterHelper.AddString(
            command, "@TenantId", log.TenantId, 256);

        PostgreSqlParameterHelper.AddString(
            command, "@CorrelationId",
            log.CorrelationId, 256);

        PostgreSqlParameterHelper.AddString(
            command, "@IpAddress", log.IpAddress, 64);

        PostgreSqlParameterHelper.AddString(
            command, "@ApplicationName",
            log.ApplicationName, 256);

        PostgreSqlParameterHelper.AddTimestamp(
            command, "@CreatedAt", log.CreatedAt);
    }
}