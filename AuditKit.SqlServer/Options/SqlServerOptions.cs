namespace AuditKit.SqlServer.Options;

/// <summary>
/// Holds SQL Server storage settings.
/// </summary>
public sealed class SqlServerOptions
{
    public string ConnectionString { get; set; }
        = string.Empty;

    // Maximum time allowed for a SQL command.
    public int CommandTimeout { get; set; } = 30;
}