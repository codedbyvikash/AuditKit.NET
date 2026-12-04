using AuditKit.SqlServer.Abstractions;
using AuditKit.SqlServer.Options;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace AuditKit.SqlServer.Services;

/// <summary>
/// Creates SQL connections using configured settings.
/// </summary>
public sealed class SqlConnectionFactory
    : ISqlConnectionFactory
{
    private readonly SqlServerOptions _options;

    public SqlConnectionFactory(
        IOptions<SqlServerOptions> options)
    {
        _options = options.Value;
    }

    // Creates a new database connection.
    public SqlConnection CreateConnection()
    {
        return new SqlConnection(
            _options.ConnectionString);
    }
}