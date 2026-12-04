namespace AuditKit.PostgreSql.Options;

/// <summary>
/// Holds PostgreSQL storage settings.
/// </summary>
public sealed class PostgreSqlOptions
{
    public string ConnectionString { get; set; }
        = string.Empty;

    // Maximum SQL command execution time in seconds.
    public int CommandTimeout { get; set; } = 30;
}