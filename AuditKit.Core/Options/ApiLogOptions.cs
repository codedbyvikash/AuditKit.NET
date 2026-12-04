namespace AuditKit.Core.Options;

/// <summary>
/// Controls HTTP request and response logging.
/// </summary>
public class ApiLogOptions
{
    public bool Enabled { get; set; } = true;

    // Sensitive request data is disabled by default.
    public bool CaptureRequestBody { get; set; } = false;

    public bool CaptureResponseBody { get; set; } = false;

    public bool CaptureRequestHeaders { get; set; } = false;

    public bool CaptureResponseHeaders { get; set; } = false;

    public bool CaptureQueryString { get; set; } = false;

    public bool CaptureIpAddress { get; set; } = false;

    public bool CaptureUserAgent { get; set; } = false;

    public bool CaptureUserInformation { get; set; } = true;

    public bool CaptureErrorMessage { get; set; } = false;

    public bool LogOnlyErrors { get; set; } = false;

    // Maximum captured body size in bytes.
    public int MaxRequestBodySize { get; set; } = 8192;

    public int MaxResponseBodySize { get; set; } = 8192;

    public HashSet<string> ExcludedPaths { get; set; }
        = new(StringComparer.OrdinalIgnoreCase)
        {
            "/swagger",
            "/health",
            "/favicon.ico"
        };

    public HashSet<string> ExcludedMethods { get; set; }
        = new(StringComparer.OrdinalIgnoreCase)
        {
            "OPTIONS"
        };

    // Headers that must never expose their values.
    public HashSet<string> SensitiveHeaders { get; set; }
        = new(StringComparer.OrdinalIgnoreCase)
        {
            "Authorization",
            "Proxy-Authorization",
            "Cookie",
            "Set-Cookie",
            "X-Api-Key"
        };
}