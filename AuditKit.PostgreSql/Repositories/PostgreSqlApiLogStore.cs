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
/// Stores HTTP request and response logs in PostgreSQL.
/// </summary>
public sealed class PostgreSqlApiLogStore
    : IApiLogStore
{
    private readonly IPostgreSqlConnectionFactory
        _connectionFactory;

    private readonly PostgreSqlOptions _options;

    private const string InsertQuery = """
        INSERT INTO audit.api_logs
        (
            id, method, path, query_string,
            request_headers, request_body,
            response_headers, response_body,
            status_code, duration_ms, is_success,
            error_message, user_id, user_name,
            tenant_id, ip_address, user_agent,
            correlation_id, application_name,
            created_at
        )
        VALUES
        (
            @Id, @Method, @Path, @QueryString,
            @RequestHeaders, @RequestBody,
            @ResponseHeaders, @ResponseBody,
            @StatusCode, @DurationMs, @IsSuccess,
            @ErrorMessage, @UserId, @UserName,
            @TenantId, @IpAddress, @UserAgent,
            @CorrelationId, @ApplicationName,
            @CreatedAt
        );
        """;

    public PostgreSqlApiLogStore(
        IPostgreSqlConnectionFactory connectionFactory,
        IOptions<PostgreSqlOptions> options)
    {
        _connectionFactory = connectionFactory;
        _options = options.Value;
    }

    // Saves a single API log.
    public Task SaveAsync(
        ApiLog log,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(log);

        return SaveRangeAsync(
            new[] { log },
            cancellationToken);
    }

    // Saves multiple API logs in one transaction.
    public async Task SaveRangeAsync(
        IEnumerable<ApiLog> logs,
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

    // Adds all API log parameters.
    private static void AddParameters(
        NpgsqlCommand command,
        ApiLog log)
    {
        PostgreSqlParameterHelper.Add(
            command, "@Id", NpgsqlDbType.Uuid, log.Id);

        PostgreSqlParameterHelper.AddString(
            command, "@Method", log.Method, 32);

        PostgreSqlParameterHelper.AddString(
            command, "@Path", log.Path);

        PostgreSqlParameterHelper.AddString(
            command, "@QueryString", log.QueryString);

        PostgreSqlParameterHelper.AddJson(
            command, "@RequestHeaders", log.RequestHeaders);

        PostgreSqlParameterHelper.AddString(
            command, "@RequestBody", log.RequestBody);

        PostgreSqlParameterHelper.AddJson(
            command, "@ResponseHeaders", log.ResponseHeaders);

        PostgreSqlParameterHelper.AddString(
            command, "@ResponseBody", log.ResponseBody);

        PostgreSqlParameterHelper.Add(
            command, "@StatusCode",
            NpgsqlDbType.Integer, log.StatusCode);

        PostgreSqlParameterHelper.Add(
            command, "@DurationMs",
            NpgsqlDbType.Bigint, log.DurationMs);

        PostgreSqlParameterHelper.Add(
            command, "@IsSuccess",
            NpgsqlDbType.Boolean, log.IsSuccess);

        PostgreSqlParameterHelper.AddString(
            command, "@ErrorMessage", log.ErrorMessage);

        PostgreSqlParameterHelper.AddString(
            command, "@UserId", log.UserId, 256);

        PostgreSqlParameterHelper.AddString(
            command, "@UserName", log.UserName, 256);

        PostgreSqlParameterHelper.AddString(
            command, "@TenantId", log.TenantId, 256);

        PostgreSqlParameterHelper.AddString(
            command, "@IpAddress", log.IpAddress, 64);

        PostgreSqlParameterHelper.AddString(
            command, "@UserAgent", log.UserAgent);

        PostgreSqlParameterHelper.AddString(
            command, "@CorrelationId",
            log.CorrelationId, 256);

        PostgreSqlParameterHelper.AddString(
            command, "@ApplicationName",
            log.ApplicationName, 256);

        PostgreSqlParameterHelper.AddTimestamp(
            command, "@CreatedAt", log.CreatedAt);
    }
}