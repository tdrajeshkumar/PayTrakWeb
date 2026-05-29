using System.Collections.Concurrent;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Processing.Contracts;
using PayTrakWeb.Business.Processing.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Processing;

namespace PayTrakWeb.Business.Processing.Services;

public sealed class PayrollProcessingOrchestrator : IPayrollProcessingOrchestrator
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<PayrollProcessingOrchestrator> _logger;
    private readonly ConcurrentDictionary<Guid, TrackingJob> _jobs = new();

    public PayrollProcessingOrchestrator(
        IServiceScopeFactory scopeFactory,
        ILogger<PayrollProcessingOrchestrator> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    public bool HasRunningJobs => _jobs.Values.Any(job => !job.IsTerminal);

    public Task<Guid> StartAsync(PayrollProcessStartRequest request)
    {
        ValidateRequest(request);

        var jobId = Guid.NewGuid();
        var tracking = TrackingJob.Create(jobId, request);
        _jobs[jobId] = tracking;

        _ = Task.Run(() => ExecuteAsync(tracking, request));
        return Task.FromResult(jobId);
    }

    public PayrollProcessJobSnapshot? GetSnapshot(Guid jobId)
    {
        return _jobs.TryGetValue(jobId, out var tracking)
            ? tracking.CreateSnapshot()
            : null;
    }

    private async Task ExecuteAsync(TrackingJob tracking, PayrollProcessStartRequest request)
    {
        tracking.MarkStarted("Payroll processing queued.");

        try
        {
            foreach (var target in request.Targets)
            {
                tracking.MarkCurrentItemRunning(target.PayGroupId, $"Starting payroll process for {target.PayGroupName}.");

                using var statusCts = new CancellationTokenSource();
                var pollingTask = PollStatusAsync(tracking, statusCts.Token);

                try
                {
                    using var scope = _scopeFactory.CreateScope();
                    var repository = scope.ServiceProvider.GetRequiredService<IPayrollProcessRepository>();
                    var workspaceService = scope.ServiceProvider.GetRequiredService<IPayrollProcessingWorkspaceService>();

                    await repository.ExecutePayrollProcessAsync(target.PayGroupId).ConfigureAwait(false);

                    statusCts.Cancel();
                    await pollingTask.ConfigureAwait(false);

                    var state = await workspaceService.GetOperationalStateAsync(target.PayGroupId).ConfigureAwait(false);
                    tracking.MarkCurrentItemCompleted(
                        target.PayGroupId,
                        "Payroll process completed.",
                        state.TemporaryPayrollRows,
                        state.TemporaryTaxRows);
                }
                catch (AppException ex)
                {
                    statusCts.Cancel();
                    await pollingTask.ConfigureAwait(false);
                    tracking.MarkCurrentItemFailed(target.PayGroupId, ex.Message);
                }
                catch (Exception ex)
                {
                    statusCts.Cancel();
                    await pollingTask.ConfigureAwait(false);
                    tracking.MarkCurrentItemFailed(target.PayGroupId, ex.Message);
                    _logger.LogError(ex, "Payroll process execution failed for pay group {PayGroupId}", target.PayGroupId);
                }
            }

            tracking.MarkFinished();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Payroll processing orchestration failed for job {JobId}", tracking.JobId);
            tracking.MarkFailed(ex.Message);
        }
    }

    private async Task PollStatusAsync(TrackingJob tracking, CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(2));

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IProcessStatusRepository>();
                var latest = await repository.GetLatestAsync(cancellationToken).ConfigureAwait(false);
                if (latest is not null)
                {
                    tracking.UpdateLatestStatus(new ProcessStatusSnapshot
                    {
                        TimeId = latest.TimeId,
                        ProcessName = latest.ProcessName,
                        StartTime = latest.StartTime,
                        StatusState = latest.StatusState,
                        StatusMessage = latest.StatusMessage,
                        ObservedOnUtc = DateTime.UtcNow
                    });
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Payroll process status polling failed for job {JobId}", tracking.JobId);
            }

            try
            {
                if (!await timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false))
                {
                    break;
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private static void ValidateRequest(PayrollProcessStartRequest request)
    {
        if (request.Targets.Count == 0)
        {
            throw new AppException("Select at least one pay group to process.");
        }

        if (string.IsNullOrWhiteSpace(request.UserName))
        {
            throw new AppException("User context is required for payroll processing.");
        }
    }

    private sealed class TrackingJob
    {
        private readonly object _sync = new();
        private readonly List<PayrollProcessJobItemSnapshot> _items;
        private string _status = "Queued";
        private string _message = "Payroll processing queued.";
        private DateTime _createdOnUtc;
        private DateTime? _startedOnUtc;
        private DateTime? _completedOnUtc;
        private ProcessStatusSnapshot? _latestStatus;

        private TrackingJob(Guid jobId, List<PayrollProcessJobItemSnapshot> items)
        {
            JobId = jobId;
            _items = items;
            _createdOnUtc = DateTime.UtcNow;
        }

        public Guid JobId { get; }

        public bool IsTerminal
        {
            get
            {
                lock (_sync)
                {
                    return string.Equals(_status, "Completed", StringComparison.OrdinalIgnoreCase)
                           || string.Equals(_status, "CompletedWithErrors", StringComparison.OrdinalIgnoreCase)
                           || string.Equals(_status, "Failed", StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        public static TrackingJob Create(Guid jobId, PayrollProcessStartRequest request)
        {
            var items = request.Targets.Select(target => new PayrollProcessJobItemSnapshot
            {
                PayGroupId = target.PayGroupId,
                PayGroupName = target.PayGroupName,
                Status = "Queued",
                Message = "Awaiting execution."
            }).ToList();

            return new TrackingJob(jobId, items);
        }

        public void MarkStarted(string message)
        {
            lock (_sync)
            {
                _status = "Running";
                _message = message;
                _startedOnUtc ??= DateTime.UtcNow;
            }
        }

        public void MarkCurrentItemRunning(int payGroupId, string message)
        {
            lock (_sync)
            {
                _status = "Running";
                _message = message;
                _startedOnUtc ??= DateTime.UtcNow;

                var item = _items.First(entry => entry.PayGroupId == payGroupId);
                item.Status = "Running";
                item.Message = message;
                item.StartedOnUtc ??= DateTime.UtcNow;
            }
        }

        public void MarkCurrentItemCompleted(int payGroupId, string message, int tempPayrollRows, int tempTaxRows)
        {
            lock (_sync)
            {
                var item = _items.First(entry => entry.PayGroupId == payGroupId);
                item.Status = "Completed";
                item.Message = message;
                item.CompletedOnUtc = DateTime.UtcNow;
                item.TemporaryPayrollRows = tempPayrollRows;
                item.TemporaryTaxRows = tempTaxRows;
                _message = message;
            }
        }

        public void MarkCurrentItemFailed(int payGroupId, string message)
        {
            lock (_sync)
            {
                var item = _items.First(entry => entry.PayGroupId == payGroupId);
                item.Status = "Failed";
                item.Message = message;
                item.CompletedOnUtc = DateTime.UtcNow;
                _message = message;
            }
        }

        public void UpdateLatestStatus(ProcessStatusSnapshot latestStatus)
        {
            lock (_sync)
            {
                _latestStatus = latestStatus;
                if (!string.IsNullOrWhiteSpace(latestStatus.ProcessName))
                {
                    _message = latestStatus.ProcessName;
                }
            }
        }

        public void MarkFinished()
        {
            lock (_sync)
            {
                _completedOnUtc = DateTime.UtcNow;
                _status = _items.Any(item => string.Equals(item.Status, "Failed", StringComparison.OrdinalIgnoreCase))
                    ? "CompletedWithErrors"
                    : "Completed";
                _message = _items.Any(item => string.Equals(item.Status, "Failed", StringComparison.OrdinalIgnoreCase))
                    ? "Payroll processing completed with one or more failed pay groups."
                    : "Payroll processing completed successfully.";
            }
        }

        public void MarkFailed(string message)
        {
            lock (_sync)
            {
                _status = "Failed";
                _message = message;
                _completedOnUtc = DateTime.UtcNow;
            }
        }

        public PayrollProcessJobSnapshot CreateSnapshot()
        {
            lock (_sync)
            {
                var completed = _items.Count(item => string.Equals(item.Status, "Completed", StringComparison.OrdinalIgnoreCase));
                var failed = _items.Count(item => string.Equals(item.Status, "Failed", StringComparison.OrdinalIgnoreCase));

                return new PayrollProcessJobSnapshot
                {
                    JobId = JobId,
                    Status = _status,
                    Message = _message,
                    CreatedOnUtc = _createdOnUtc,
                    StartedOnUtc = _startedOnUtc,
                    CompletedOnUtc = _completedOnUtc,
                    LatestStatus = _latestStatus is null
                        ? null
                        : new ProcessStatusSnapshot
                        {
                            TimeId = _latestStatus.TimeId,
                            ProcessName = _latestStatus.ProcessName,
                            StartTime = _latestStatus.StartTime,
                            StatusState = _latestStatus.StatusState,
                            StatusMessage = _latestStatus.StatusMessage,
                            ObservedOnUtc = _latestStatus.ObservedOnUtc
                        },
                    Items = _items.Select(item => new PayrollProcessJobItemSnapshot
                    {
                        PayGroupId = item.PayGroupId,
                        PayGroupName = item.PayGroupName,
                        Status = item.Status,
                        Message = item.Message,
                        StartedOnUtc = item.StartedOnUtc,
                        CompletedOnUtc = item.CompletedOnUtc,
                        TemporaryPayrollRows = item.TemporaryPayrollRows,
                        TemporaryTaxRows = item.TemporaryTaxRows
                    }).ToList(),
                    Metrics = new PayrollProcessMetrics
                    {
                        TotalPayGroups = _items.Count,
                        CompletedPayGroups = completed,
                        FailedPayGroups = failed,
                        Duration = (_completedOnUtc ?? DateTime.UtcNow) - _createdOnUtc
                    }
                };
            }
        }
    }
}
