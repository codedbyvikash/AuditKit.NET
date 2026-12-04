using Npgsql;

namespace AuditKit.PostgreSql.Abstractions;

/// <summary>
/// Provides PostgreSQL database connections.
/// </summary>
public interface IPostgreSqlConnectionFactory
{
    NpgsqlConnection CreateConnection();
}