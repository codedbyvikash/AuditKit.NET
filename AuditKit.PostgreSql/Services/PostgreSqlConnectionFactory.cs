using AuditKit.PostgreSql.Abstractions;
using AuditKit.PostgreSql.Options;
using Microsoft.Extensions.Options;
using Npgsql;

namespace AuditKit.PostgreSql.Services;

/// <summary>
/// Creates PostgreSQL database connections.
/// </summary>
public sealed class PostgreSqlConnectionFactory
    : IPostgreSqlConnectionFactory
{
    private readonly PostgreSqlOptions _options;

    public PostgreSqlConnectionFactory(
        IOptions<PostgreSqlOptions> options)
    {
        _options = options.Value;
    }

    // Creates a new database connection.
    public NpgsqlConnection CreateConnection()
    {
        return new NpgsqlConnection(
            _options.ConnectionString);
    }
}