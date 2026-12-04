using Npgsql;
using NpgsqlTypes;

namespace AuditKit.PostgreSql.Helpers;

/// <summary>
/// Adds typed parameters to PostgreSQL commands.
/// </summary>
internal static class PostgreSqlParameterHelper
{
    // Adds a parameter and handles null values.
    public static void Add(
        NpgsqlCommand command,
        string name,
        NpgsqlDbType type,
        object? value)
    {
        command.Parameters.Add(name, type).Value =
            value ?? DBNull.Value;
    }

    // Adds a string parameter with optional length validation.
    public static void AddString(
        NpgsqlCommand command,
        string name,
        string? value,
        int maxLength = -1)
    {
        if (maxLength > 0 && value?.Length > maxLength)
        {
            throw new ArgumentException(
                $"Value for {name} exceeds {maxLength} characters.");
        }

        Add(
            command,
            name,
            maxLength > 0
                ? NpgsqlDbType.Varchar
                : NpgsqlDbType.Text,
            value);
    }

    // Adds a JSONB parameter.
    public static void AddJson(
        NpgsqlCommand command,
        string name,
        string? value)
    {
        Add(command, name, NpgsqlDbType.Jsonb, value);
    }

    // Converts timestamps to UTC before storing them.
    public static void AddTimestamp(
        NpgsqlCommand command,
        string name,
        DateTimeOffset value)
    {
        Add(
            command,
            name,
            NpgsqlDbType.TimestampTz,
            value.ToUniversalTime());
    }
}