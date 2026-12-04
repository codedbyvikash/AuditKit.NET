using System.Data;
using AuditKit.Core.Abstractions;
using AuditKit.Core.Models;
using AuditKit.SqlServer.Abstractions;
using AuditKit.SqlServer.Options;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace AuditKit.SqlServer.Repositories;

/// <summary>
/// Stores HTTP request and response logs in SQL Server.
/// </summary>
public sealed class SqlServerApiLogStore : IApiLogStore
{
    private readonly ISqlConnectionFactory _connectionFactory;
    private readonly SqlServerOptions _options;

    private const string InsertQuery = """
        INSERT INTO audit.ApiLogs
        (
            Id, Method, Path, QueryString,
            RequestHeaders, RequestBody,
            ResponseHeaders, ResponseBody,
            StatusCode, DurationMs, IsSuccess,
            ErrorMessage, UserId, UserName, TenantId,
            IpAddress, UserAgent, CorrelationId,
            ApplicationName, CreatedAt
        )
        VALUES
        (
            @Id, @Method, @Path, @QueryString,
            @RequestHeaders, @RequestBody,
            @ResponseHeaders, @ResponseBody,
            @StatusCode, @DurationMs, @IsSuccess,
            @ErrorMessage, @UserId, @UserName, @TenantId,
            @IpAddress, @UserAgent, @CorrelationId,
            @ApplicationName, @CreatedAt
        );
        """;

    public SqlServerApiLogStore(
        ISqlConnectionFactory connectionFactory,
        IOptions<SqlServerOptions> options)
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

    // Adds safe SQL parameters for the API log.
    private static void AddParameters(
        SqlCommand command,
        ApiLog log)
    {
        command.Parameters.Add(
            "@Id", SqlDbType.UniqueIdentifier).Value = log.Id;

        AddString(command, "@Method", log.Method, 32);
        AddString(command, "@Path", log.Path);
        AddString(command, "@QueryString", log.QueryString);

        AddString(command, "@RequestHeaders",
            log.RequestHeaders);

        AddString(command, "@RequestBody", log.RequestBody);

        AddString(command, "@ResponseHeaders",
            log.ResponseHeaders);

        AddString(command, "@ResponseBody", log.ResponseBody);

        command.Parameters.Add(
            "@StatusCode", SqlDbType.Int).Value =
                log.StatusCode;

        command.Parameters.Add(
            "@DurationMs", SqlDbType.BigInt).Value =
                log.DurationMs;

        command.Parameters.Add(
            "@IsSuccess", SqlDbType.Bit).Value =
                log.IsSuccess;

        AddString(command, "@ErrorMessage", log.ErrorMessage);
        AddString(command, "@UserId", log.UserId, 256);
        AddString(command, "@UserName", log.UserName, 256);
        AddString(command, "@TenantId", log.TenantId, 256);
        AddString(command, "@IpAddress", log.IpAddress, 64);
        AddString(command, "@UserAgent", log.UserAgent);

        AddString(command, "@CorrelationId",
            log.CorrelationId, 256);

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