namespace AuditKit.Core.Enums;

/// <summary>
/// Defines how the application handles logging failures.
/// </summary>
public enum AuditFailureBehavior
{
    Ignore = 1,
    Throw = 2
}