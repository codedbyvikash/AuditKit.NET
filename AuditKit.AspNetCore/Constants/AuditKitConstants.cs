namespace AuditKit.AspNetCore.Constants;

/// <summary>
/// Holds common values used by AuditKit middleware.
/// </summary>
public static class AuditKitConstants
{
    public const string CorrelationIdHeader =
        "X-Correlation-ID";

    public const string CorrelationIdKey =
        "AuditKit.CorrelationId";

    public const string MaskValue = "******";
}