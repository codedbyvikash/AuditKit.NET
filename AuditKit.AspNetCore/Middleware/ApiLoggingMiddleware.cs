using System.Diagnostics;
using System.Text;
using AuditKit.AspNetCore.Helpers;
using AuditKit.AspNetCore.Streams;
using AuditKit.Core.Abstractions;
using AuditKit.Core.Enums;
using AuditKit.Core.Models;
using AuditKit.Core.Options;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AuditKit.AspNetCore.Middleware;

/// <summary>
/// Captures HTTP requests, responses and execution time.
/// </summary>
public sealed class ApiLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly AuditKitOptions _options;
    private readonly ILogger<ApiLoggingMiddleware> _logger;

    public ApiLoggingMiddleware(
        RequestDelegate next,
        IOptions<AuditKitOptions> options,
        ILogger<ApiLoggingMiddleware> logger)
    {
        _next = next;
        _options = options.Value;
        _logger = logger;
    }

    // Processes and records an HTTP request.
    public async Task InvokeAsync(
        HttpContext context,
        IApiLogStore apiLogStore,
        IAuditContextProvider contextProvider)
    {
        if (!ShouldLog(context))
        {
            await _next(context);
            return;
        }

        var stopwatch = Stopwatch.StartNew();

        var originalResponseBody = context.Response.Body;

        ResponseCaptureStream? captureStream = null;

        Exception? requestException = null;

        var log = new ApiLog
        {
            Method = context.Request.Method,
            Path = context.Request.Path.Value ?? "/",
            CreatedAt = DateTimeOffset.UtcNow
        };

        try
        {
            // Logging failures should not block normal requests.
            try
            {
                await CaptureRequestAsync(context, log);
            }
            catch (Exception exception)
                when (exception is not OperationCanceledException)
            {
                _logger.LogWarning(
                    "AuditKit request capture failed. Error type: {ErrorType}",
                    exception.GetType().Name);

                if (_options.FailureBehavior
                    == AuditFailureBehavior.Throw)
                {
                    throw;
                }
            }

            // Capture response data only when enabled.
            if (_options.ApiLog.CaptureResponseBody)
            {
                captureStream = new ResponseCaptureStream(
                    originalResponseBody,
                    _options.ApiLog.MaxResponseBodySize);

                context.Response.Body = captureStream;
            }

            await _next(context);
        }
        catch (Exception exception)
        {
            requestException = exception;

            // Let the application handle its own exception.
            throw;
        }
        finally
        {
            stopwatch.Stop();

            // Restore the original response stream.
            context.Response.Body = originalResponseBody;

            try
            {
                CompleteLog(
                    context,
                    log,
                    contextProvider,
                    captureStream,
                    requestException,
                    stopwatch.ElapsedMilliseconds);

                if (!_options.ApiLog.LogOnlyErrors
                    || !log.IsSuccess)
                {
                    await apiLogStore.SaveAsync(
                        log,
                        CancellationToken.None);
                }
            }
            catch (Exception exception)
            {
                HandleLoggingFailure(
                    context,
                    exception,
                    requestException);
            }
            finally
            {
                captureStream?.Dispose();
            }
        }
    }

    // Checks whether the request should be logged.
    private bool ShouldLog(HttpContext context)
    {
        if (!_options.Enabled || !_options.ApiLog.Enabled)
            return false;

        var method = context.Request.Method;

        if (_options.ApiLog.ExcludedMethods.Contains(
            method,
            StringComparer.OrdinalIgnoreCase))
        {
            return false;
        }

        foreach (var path in _options.ApiLog.ExcludedPaths)
        {
            if (string.IsNullOrWhiteSpace(path))
                continue;

            if (context.Request.Path.StartsWithSegments(
                new PathString(path),
                StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }

        return true;
    }

    // Captures configured request information.
    private async Task CaptureRequestAsync(
        HttpContext context,
        ApiLog log)
    {
        var options = _options.ApiLog;

        if (options.CaptureQueryString)
        {
            log.QueryString =
                HttpDataMaskingHelper.MaskQueryString(
                    context.Request.Query,
                    _options);
        }

        if (options.CaptureRequestHeaders)
        {
            log.RequestHeaders =
                HttpDataMaskingHelper.MaskHeaders(
                    context.Request.Headers,
                    _options);
        }

        if (options.CaptureUserAgent)
        {
            log.UserAgent =
                context.Request.Headers.UserAgent.ToString();
        }

        if (options.CaptureRequestBody)
        {
            log.RequestBody =
                await ReadRequestBodyAsync(context.Request);
        }
    }

    // Reads a limited JSON request body.
    private async Task<string?> ReadRequestBodyAsync(
        HttpRequest request)
    {
        if (!IsJsonContentType(request.ContentType))
            return null;

        var maxSize = _options.ApiLog.MaxRequestBodySize;

        if (maxSize <= 0)
            return null;

        if (request.ContentLength > maxSize)
            return "[Body exceeds capture limit]";

        request.EnableBuffering();

        var originalPosition = request.Body.Position;

        try
        {
            request.Body.Position = 0;

            var buffer = new byte[maxSize + 1];

            var totalBytes = 0;

            while (totalBytes < buffer.Length)
            {
                var bytesRead = await request.Body.ReadAsync(
                    buffer.AsMemory(
                        totalBytes,
                        buffer.Length - totalBytes),
                    request.HttpContext.RequestAborted);

                if (bytesRead == 0)
                    break;

                totalBytes += bytesRead;
            }

            if (totalBytes > maxSize)
                return "[Body exceeds capture limit]";

            var body = Encoding.UTF8.GetString(
                buffer,
                0,
                totalBytes);

            return HttpDataMaskingHelper.MaskJson(
                body,
                _options);
        }
        finally
        {
            // Allow the controller to read the body again.
            request.Body.Position = originalPosition;
        }
    }

    // Adds response and user information to the log.
    private void CompleteLog(
        HttpContext context,
        ApiLog log,
        IAuditContextProvider contextProvider,
        ResponseCaptureStream? captureStream,
        Exception? requestException,
        long duration)
    {
        var options = _options.ApiLog;

        var auditContext = contextProvider.GetContext();

        log.DurationMs = duration;

        log.StatusCode = requestException != null
                         && !context.Response.HasStarted
            ? StatusCodes.Status500InternalServerError
            : context.Response.StatusCode;

        log.IsSuccess = requestException == null
                        && log.StatusCode >= 200
                        && log.StatusCode < 400;

        log.UserId = options.CaptureUserInformation
            ? auditContext.UserId
            : null;

        log.UserName = options.CaptureUserInformation
            ? auditContext.UserName
            : null;

        log.TenantId = auditContext.TenantId;

        log.IpAddress = options.CaptureIpAddress
            ? auditContext.IpAddress
            : null;

        log.CorrelationId = auditContext.CorrelationId;

        log.ApplicationName = auditContext.ApplicationName
                              ?? _options.ApplicationName;

        if (options.CaptureResponseHeaders)
        {
            log.ResponseHeaders =
                HttpDataMaskingHelper.MaskHeaders(
                    context.Response.Headers,
                    _options);
        }

        if (options.CaptureErrorMessage
            && requestException != null)
        {
            // Avoid exposing sensitive exception messages.
            log.ErrorMessage =
                requestException.GetType().Name;
        }

        if (captureStream != null
            && IsJsonContentType(context.Response.ContentType))
        {
            log.ResponseBody = captureStream.IsTruncated
                ? "[Body exceeds capture limit]"
                : HttpDataMaskingHelper.MaskJson(
                    Encoding.UTF8.GetString(
                        captureStream.GetCapturedBytes()),
                    _options);
        }
    }

    // Checks whether a content type contains JSON.
    private static bool IsJsonContentType(string? contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType))
            return false;

        var mediaType = contentType
            .Split(';')[0]
            .Trim();

        return mediaType.Equals(
                   "application/json",
                   StringComparison.OrdinalIgnoreCase)
               || mediaType.EndsWith(
                   "+json",
                   StringComparison.OrdinalIgnoreCase);
    }

    // Handles errors raised while storing API logs.
    private void HandleLoggingFailure(
        HttpContext context,
        Exception exception,
        Exception? requestException)
    {
        _logger.LogError(
            "AuditKit API logging failed. Error type: {ErrorType}",
            exception.GetType().Name);

        // Never replace the original application exception.
        if (requestException != null)
            return;

        // Do not throw after the response has started.
        if (_options.FailureBehavior
                == AuditFailureBehavior.Throw
            && !context.Response.HasStarted)
        {
            throw new InvalidOperationException(
                "AuditKit failed to save the API log.",
                exception);
        }
    }
}