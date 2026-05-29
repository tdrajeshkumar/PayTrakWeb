using PayTrakWeb.Business.Processing.Contracts;
using PayTrakWeb.Business.Processing.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Processing;

namespace PayTrakWeb.Business.Processing.Services;

public sealed class PayrollProcessingWorkspaceService : IPayrollProcessingWorkspaceService
{
    private readonly IPayrollProcessRepository _repository;
    private readonly IProcessStatusRepository _statusRepository;
    private readonly IPayrollProcessingOrchestrator _orchestrator;

    public PayrollProcessingWorkspaceService(
        IPayrollProcessRepository repository,
        IProcessStatusRepository statusRepository,
        IPayrollProcessingOrchestrator orchestrator)
    {
        _repository = repository;
        _statusRepository = statusRepository;
        _orchestrator = orchestrator;
    }

    public async Task<PayrollOperationalState> GetOperationalStateAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        EnsurePayGroupSelected(payGroupId);

        var record = await _repository.GetOperationalStateAsync(payGroupId, cancellationToken).ConfigureAwait(false);
        if (!record.PayGroupExists)
        {
            throw new AppException("Selected pay group was not found.");
        }

        var latestStatus = await _statusRepository.GetLatestAsync(cancellationToken).ConfigureAwait(false);
        return new PayrollOperationalState
        {
            PayGroupId = record.PayGroupId,
            PayGroupName = record.PayGroupName,
            PayGroupShortName = record.PayGroupShortName,
            WageFromDate = record.WageFromDate,
            WageToDate = record.WageToDate,
            ActiveEmployeeCount = record.ActiveEmployeeCount,
            SelectedEmployeeCount = record.SelectedEmployeeCount,
            TemporaryPayrollRows = record.TemporaryPayrollRows,
            TemporaryTaxRows = record.TemporaryTaxRows,
            HasTemporaryPayroll = record.TemporaryPayrollRows > 0,
            HasTemporaryTax = record.TemporaryTaxRows > 0,
            CanProcess = record.ActiveEmployeeCount > 0
                         && record.WageFromDate != DateTime.MinValue
                         && record.WageToDate != DateTime.MinValue,
            ProcessAlreadyRunning = _orchestrator.HasRunningJobs,
            LatestStatus = latestStatus is null
                ? null
                : new ProcessStatusSnapshot
                {
                    TimeId = latestStatus.TimeId,
                    ProcessName = latestStatus.ProcessName,
                    StartTime = latestStatus.StartTime,
                    StatusState = latestStatus.StatusState,
                    StatusMessage = latestStatus.StatusMessage,
                    ObservedOnUtc = DateTime.UtcNow
                }
        };
    }

    public async Task<PayrollLaunchReadiness> GetLaunchReadinessAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        EnsurePayGroupSelected(payGroupId);

        var record = await _repository.GetLaunchReadinessAsync(payGroupId, cancellationToken).ConfigureAwait(false);
        if (!record.PayGroupExists)
        {
            throw new AppException("Selected pay group was not found.");
        }

        var readiness = new PayrollLaunchReadiness
        {
            PayGroupId = record.PayGroupId,
            WageFromDate = record.WageFromDate,
            WageToDate = record.WageToDate,
            SelectedEmployeeCount = record.SelectedEmployeeCount,
            HasProcessedSelections = record.ProcessedSelectionCount > 0
        };

        readiness.BlockingReason = ResolveBlockingReason(record, readiness.HasProcessedSelections);
        readiness.CanLaunch = string.IsNullOrWhiteSpace(readiness.BlockingReason);
        return readiness;
    }

    public async Task<IReadOnlyList<PayrollProcessEmployee>> GetEmployeesAsync(
        int payGroupId,
        string? searchText,
        CancellationToken cancellationToken = default)
    {
        EnsurePayGroupSelected(payGroupId);

        var employees = await _repository.GetEmployeesAsync(payGroupId, searchText, cancellationToken).ConfigureAwait(false);
        return employees.Select(MapEmployee).ToList();
    }

    public async Task<IReadOnlyList<PayrollProcessEmployee>> LoadSelectedEmployeesAsync(
        int payGroupId,
        CancellationToken cancellationToken = default)
    {
        EnsurePayGroupSelected(payGroupId);

        var employees = await _repository.LoadSelectedEmployeesAsync(payGroupId, cancellationToken).ConfigureAwait(false);
        return employees.Select(MapEmployee).ToList();
    }

    public async Task SaveSelectedEmployeesAsync(
        int payGroupId,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken = default)
    {
        EnsurePayGroupSelected(payGroupId);

        var normalized = NormalizeEmployeeCodes(employeeCodes);
        if (normalized.Count == 0)
        {
            throw new AppException("Please select at least one employee.");
        }

        await _repository.SaveSelectedEmployeesAsync(payGroupId, normalized, cancellationToken).ConfigureAwait(false);
    }

    public async Task ClearSelectedEmployeesAsync(int payGroupId, CancellationToken cancellationToken = default)
    {
        EnsurePayGroupSelected(payGroupId);
        await _repository.ClearSelectedEmployeesAsync(payGroupId, cancellationToken).ConfigureAwait(false);
    }

    private static PayrollProcessEmployee MapEmployee(Data.Models.Processing.PayrollProcessEmployeeRecord record)
    {
        return new PayrollProcessEmployee
        {
            Id = record.Id,
            EmployeeCode = record.EmployeeCode,
            EmployeeName = record.EmployeeName,
            IsSelected = record.IsSelected
        };
    }

    private static List<string> NormalizeEmployeeCodes(IReadOnlyCollection<string> employeeCodes)
    {
        return employeeCodes
            .Where(code => !string.IsNullOrWhiteSpace(code))
            .Select(code => code.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static void EnsurePayGroupSelected(int payGroupId)
    {
        if (payGroupId <= 0)
        {
            throw new AppException("Please select a pay group first.");
        }
    }

    private static string ResolveBlockingReason(Data.Models.Processing.PayrollLaunchReadinessRecord record, bool hasProcessedSelections)
    {
        if (record.WageFromDate == DateTime.MinValue || record.WageToDate == DateTime.MinValue)
        {
            return "Selected pay group does not have a valid wage period.";
        }

        if (record.SelectedEmployeeCount <= 0)
        {
            return "Select and save employees before launching payroll processing.";
        }

        if (hasProcessedSelections)
        {
            return "Selected employees were already processed. Re-save or clear selection before rerun.";
        }

        if (!record.CanAcquireGlobalLock || !record.CanAcquirePayGroupLock)
        {
            return "Payroll processing is already running and launch is blocked.";
        }

        return string.Empty;
    }
}
