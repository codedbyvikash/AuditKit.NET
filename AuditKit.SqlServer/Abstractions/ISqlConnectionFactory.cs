using Microsoft.Data.SqlClient;

namespace AuditKit.SqlServer.Abstractions;

/// <summary>
/// Provides SQL Server database connections.
/// </summary>
public interface ISqlConnectionFactory
{
    SqlConnection CreateConnection();
}