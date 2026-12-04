using System.Runtime.CompilerServices;
using AuditKit.Core.Abstractions;
using AuditKit.Core.Enums;
using AuditKit.Core.Options;
using AuditKit.EntityFrameworkCore.Models;
using AuditKit.EntityFrameworkCore.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AuditKit.EntityFrameworkCore.Interceptors;

/// <summary>
/// Captures and stores entity changes during SaveChanges.
/// </summary>
internal sealed class AuditSaveChangesInterceptor
    : SaveChangesInterceptor
{
    private readonly AuditEntryBuilder _entryBuilder;
    private readonly IAuditLogStore _auditLogStore;
    private readonly IAuditContextProvider _contextProvider;
    private readonly AuditKitOptions _options;

    private readonly ILogger<AuditSaveChangesInterceptor>
        _logger;

    // Keeps pending changes separate for each DbContext.
    private readonly ConditionalWeakTable<
        DbContext, List<PendingAuditEntry>> _pendingEntries
        = new();

    public AuditSaveChangesInterceptor(
        AuditEntryBuilder entryBuilder,
        IAuditLogStore auditLogStore,
        IAuditContextProvider contextProvider,
        IOptions<AuditKitOptions> options,
        ILogger<AuditSaveChangesInterceptor> logger)
    {
        _entryBuilder = entryBuilder;
        _auditLogStore = auditLogStore;
        _contextProvider = contextProvider;
        _options = options.Value;
        _logger = logger;
    }

    // Captures changes before a synchronous save.
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        if (!result.HasResult)
            CaptureChanges(eventData.Context);

        return result;
    }

    // Captures changes before an asynchronous save.
    public override ValueTask<InterceptionResult<int>>
        SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!result.HasResult)
            CaptureChanges(eventData.Context);

        return ValueTask.FromResult(result);
    }

    // Stores audit logs after a synchronous save.
    public override int SavedChanges(
        SaveChangesCompletedEventData eventData,
        int result)
    {
        SaveAuditLogsAsync(
            eventData.Context,
            CancellationToken.None)
            .GetAwaiter()
            .GetResult();

        return result;
    }

    // Stores audit logs after an asynchronous save.
    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        await SaveAuditLogsAsync(
            eventData.Context,
            CancellationToken.None)
            .ConfigureAwait(false);

        return result;
    }

    // Removes pending logs when a save fails.
    public override void SaveChangesFailed(
        DbContextErrorEventData eventData)
    {
        ClearEntries(eventData.Context);
    }

    // Removes pending logs when an async save fails.
    public override Task SaveChangesFailedAsync(
        DbContextErrorEventData eventData,
        CancellationToken cancellationToken = default)
    {
        ClearEntries(eventData.Context);

        return Task.CompletedTask;
    }

    // Removes pending logs when a save is cancelled.
    public override void SaveChangesCanceled(
        DbContextEventData eventData)
    {
        ClearEntries(eventData.Context);
    }

    // Removes pending logs when an async save is cancelled.
    public override Task SaveChangesCanceledAsync(
        DbContextEventData eventData,
        CancellationToken cancellationToken = default)
    {
        ClearEntries(eventData.Context);

        return Task.CompletedTask;
    }

    // Captures entity changes when auditing is enabled.
    private void CaptureChanges(DbContext? context)
    {
        if (context == null)
            return;

        ClearEntries(context);

        if (!_options.Enabled || !_options.AuditLog.Enabled)
            return;

        try
        {
            var entries = _entryBuilder.CaptureChanges(context);

            if (entries.Count > 0)
            {
                _pendingEntries.Add(context, entries);
            }
        }
        catch (Exception exception)
        {
            HandleFailure(exception);
        }
    }

    // Stores the captured changes after SaveChanges.
    private async Task SaveAuditLogsAsync(
        DbContext? context,
        CancellationToken cancellationToken)
    {
        if (context == null)
            return;

        if (!_pendingEntries.TryGetValue(
            context, out var entries))
        {
            return;
        }

        // Remove entries before writing to avoid duplicate saves.
        ClearEntries(context);

        try
        {
            var auditContext = _contextProvider.GetContext();

            var logs = entries
                .Select(entry =>
                    _entryBuilder.Build(entry, auditContext))
                .ToList();

            await _auditLogStore.SaveRangeAsync(
                logs,
                cancellationToken)
                .ConfigureAwait(false);
        }
        catch (Exception exception)
        {
            HandleFailure(exception);
        }
    }

    // Removes pending entries for the current context.
    private void ClearEntries(DbContext? context)
    {
        if (context != null)
        {
            _pendingEntries.Remove(context);
        }
    }

    // Handles errors based on the configured failure behavior.
    private void HandleFailure(Exception exception)
    {
        // Avoid writing sensitive exception details to logs.
        _logger.LogError(
            "AuditKit logging failed. Error type: {ErrorType}",
            exception.GetType().Name);

        if (_options.FailureBehavior
            == AuditFailureBehavior.Throw)
        {
            throw new InvalidOperationException(
                "AuditKit failed to process audit logs.",
                exception);
        }
    }
}