using AuditKit.Core.Enums;

namespace AuditKit.Core.Options;

/// <summary>
/// Holds the main AuditKit configuration.
/// </summary>
public class AuditKitOptions
{
    public bool Enabled { get; set; } = true;

    public string ApplicationName { get; set; }
        = "Application";

    public AuditFailureBehavior FailureBehavior { get; set; }
        = AuditFailureBehavior.Ignore;

    public AuditLogOptions AuditLog { get; set; } = new();

    public ApiLogOptions ApiLog { get; set; } = new();

    public string MaskValue { get; set; } = "******";

    // Common fields that must not expose sensitive values.
    public HashSet<string> SensitiveFields { get; set; }
        = new(StringComparer.OrdinalIgnoreCase)
        {
            "Password",
            "PasswordHash",
            "OldPassword",
            "NewPassword",
            "ConfirmPassword",
            "Token",
            "AccessToken",
            "RefreshToken",
            "Authorization",
            "Secret",
            "ClientSecret",
            "ApiKey",
            "ConnectionString",
            "CreditCardNumber",
            "CardNumber",
            "CVV",
            "OTP",
            "PIN"
        };
}