using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Transactions.LeaveEntry.Contracts;
using PayTrakWeb.Business.Transactions.LeaveEntry.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Transactions;
using PayTrakWeb.Data.Models.Transactions;

namespace PayTrakWeb.Business.Transactions.LeaveEntry.Services;

public sealed class LeaveEntryWorkspaceService : ILeaveEntryWorkspaceService
{
    private const string LossOfPayCode = "LOP";
    private readonly ILeaveEntryRepository _repository;
    private readonly ILogger<LeaveEntryWorkspaceService> _logger;

    public LeaveEntryWorkspaceService(
        ILeaveEntryRepository repository,
        ILogger<LeaveEntryWorkspaceService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<LeaveEntryWorkspace> LoadAsync(
        LeaveEntryWorkspaceRequest request,
        CancellationToken cancellationToken = default)
    {
        var lookup = await LoadLookupAsync(cancellationToken).ConfigureAwait(false);
        LeaveEntryPayGroupPeriod? period = null;
        LeaveEntryEmployee? employee = null;
        IReadOnlyList<LeaveEntryRow> rows = [];

        if (request.PayGroupId > 0)
        {
            period = await LoadPayGroupPeriodAsync(request.PayGroupId, cancellationToken).ConfigureAwait(false);

            if (!string.IsNullOrWhiteSpace(request.EmployeeCode))
            {
                employee = await LoadEmployeeAsync(request.PayGroupId, request.EmployeeCode, cancellationToken).ConfigureAwait(false);
            }

            rows = (await _repository.GetEntriesAsync(
                    request.PayGroupId,
                    NormalizeEmployeeCode(request.EmployeeCode),
                    request.LeaveTypeId,
                    period.WageDateFrom,
                    period.WageDateTo,
                    cancellationToken).ConfigureAwait(false))
                .Select(Map)
                .ToList();
        }

        return new LeaveEntryWorkspace
        {
            Lookup = lookup,
            PayGroupPeriod = period,
            Employee = employee,
            Rows = rows
        };
    }

    public async Task<LeaveEntrySaveResult> SaveAsync(
        LeaveEntrySaveRequest request,
        CancellationToken cancellationToken = default)
    {
        var operationId = Guid.NewGuid();
        var lookup = await LoadLookupAsync(cancellationToken).ConfigureAwait(false);
        var leaveType = lookup.LeaveTypes.FirstOrDefault(item => item.Id == request.LeaveTypeId)
            ?? throw new AppException("Select a valid leave type.");
        var mode = leaveType.IsLossOfPay ? LeaveEntryMode.LossOfPay : LeaveEntryMode.StandardLeave;

        try
        {
            ValidateBaseRequest(request);

            var period = await LoadPayGroupPeriodAsync(request.PayGroupId, cancellationToken).ConfigureAwait(false);
            var employee = await LoadEmployeeAsync(request.PayGroupId, request.EmployeeCode, cancellationToken).ConfigureAwait(false);

            if (mode == LeaveEntryMode.LossOfPay)
            {
                await ValidateLossOfPayAsync(request, period, cancellationToken).ConfigureAwait(false);
            }

            var saveRecord = new LeaveEntrySaveRecord
            {
                Id = request.Id,
                PayGroupId = period.PayGroupId,
                EmployeeCode = employee.EmployeeCode,
                LeaveTypeId = leaveType.Id,
                LeaveTypeCode = leaveType.Code,
                FromDate = request.FromDate.Date,
                ToDate = request.ToDate.Date,
                TotalDays = request.TotalDays,
                Balance = request.Balance,
                CompOffDate = request.CompOffDate?.Date,
                Reason = request.Reason,
                WageDateFrom = period.WageDateFrom.Date,
                WageDateTo = period.WageDateTo.Date,
                UserName = NormalizeUserName(request.UserName)
            };

            var id = await PersistAsync(mode, saveRecord, cancellationToken).ConfigureAwait(false);
            if (mode == LeaveEntryMode.LossOfPay)
            {
                await WriteLossOfPayAuditAsync(operationId, saveRecord, true, "Loss of pay saved successfully.", cancellationToken).ConfigureAwait(false);
            }

            return new LeaveEntrySaveResult
            {
                Success = true,
                Id = id,
                Mode = mode,
                Message = mode == LeaveEntryMode.LossOfPay
                    ? "Loss of pay entry saved. Payroll processing will consume this operational input."
                    : "Leave entry saved."
            };
        }
        catch (Exception ex) when (mode == LeaveEntryMode.LossOfPay)
        {
            var audit = BuildAudit(operationId, request, leaveType, false, ex.Message);
            await TryWriteAuditAsync(audit, cancellationToken).ConfigureAwait(false);
            _logger.LogWarning(ex, "Loss of pay save failed for {EmployeeCode}", request.EmployeeCode);
            throw;
        }
    }

    private async Task<int> PersistAsync(LeaveEntryMode mode, LeaveEntrySaveRecord record, CancellationToken cancellationToken)
    {
        if (mode == LeaveEntryMode.LossOfPay)
        {
            if (record.Id > 0)
            {
                await _repository.UpdateLossOfPayAsync(record, cancellationToken).ConfigureAwait(false);
                return record.Id;
            }

            return await _repository.InsertLossOfPayAsync(record, cancellationToken).ConfigureAwait(false);
        }

        if (record.Id > 0)
        {
            await _repository.UpdateStandardLeaveAsync(record, cancellationToken).ConfigureAwait(false);
            return record.Id;
        }

        return await _repository.InsertStandardLeaveAsync(record, cancellationToken).ConfigureAwait(false);
    }

    private async Task ValidateLossOfPayAsync(
        LeaveEntrySaveRequest request,
        LeaveEntryPayGroupPeriod period,
        CancellationToken cancellationToken)
    {
        if (request.FromDate.Date < period.WageDateFrom.Date || request.ToDate.Date > period.WageDateTo.Date)
        {
            throw new AppException("Loss of pay dates must stay inside the selected pay group wage period.");
        }

        var overlaps = await _repository.HasLossOfPayOverlapAsync(
            request.EmployeeCode.Trim(),
            request.PayGroupId,
            request.FromDate.Date,
            request.ToDate.Date,
            request.Id,
            cancellationToken).ConfigureAwait(false);

        if (overlaps)
        {
            throw new AppException("An overlapping loss of pay entry already exists for this employee and period.");
        }
    }

    private static void ValidateBaseRequest(LeaveEntrySaveRequest request)
    {
        if (request.PayGroupId <= 0)
        {
            throw new AppException("Select a pay group.");
        }

        if (string.IsNullOrWhiteSpace(request.EmployeeCode))
        {
            throw new AppException("Enter an employee code.");
        }

        if (request.LeaveTypeId <= 0)
        {
            throw new AppException("Select a leave type.");
        }

        if (request.FromDate == default || request.ToDate == default)
        {
            throw new AppException("Select leave from and to dates.");
        }

        if (request.ToDate.Date < request.FromDate.Date)
        {
            throw new AppException("Leave to date cannot be earlier than leave from date.");
        }

        if (request.TotalDays <= 0)
        {
            throw new AppException("Enter leave days greater than zero.");
        }
    }

    private async Task<LeaveEntryLookup> LoadLookupAsync(CancellationToken cancellationToken)
    {
        var lookup = await _repository.GetLookupsAsync(cancellationToken).ConfigureAwait(false);
        return new LeaveEntryLookup
        {
            LeaveTypes = lookup.LeaveTypes.Select(item => new LeaveTypeOption
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name
            }).ToList()
        };
    }

    private async Task<LeaveEntryPayGroupPeriod> LoadPayGroupPeriodAsync(int payGroupId, CancellationToken cancellationToken)
    {
        var period = await _repository.GetPayGroupPeriodAsync(payGroupId, cancellationToken).ConfigureAwait(false);
        if (!period.Exists)
        {
            throw new AppException("Selected pay group was not found.");
        }

        if (period.WageDateFrom == DateTime.MinValue || period.WageDateTo == DateTime.MinValue)
        {
            throw new AppException("Selected pay group does not have a valid wage period.");
        }

        return new LeaveEntryPayGroupPeriod
        {
            PayGroupId = period.PayGroupId,
            PayGroupName = period.PayGroupName,
            PayGroupShortName = period.PayGroupShortName,
            WageDateFrom = period.WageDateFrom,
            WageDateTo = period.WageDateTo
        };
    }

    private async Task<LeaveEntryEmployee> LoadEmployeeAsync(int payGroupId, string employeeCode, CancellationToken cancellationToken)
    {
        var employee = await _repository.GetEmployeeAsync(payGroupId, employeeCode.Trim(), cancellationToken).ConfigureAwait(false);
        if (employee is null || !employee.Exists)
        {
            throw new AppException("Employee was not found in the selected pay group.");
        }

        return new LeaveEntryEmployee
        {
            EmployeeCode = employee.EmployeeCode,
            EmployeeName = employee.EmployeeName,
            PayGroupId = employee.PayGroupId
        };
    }

    private async Task WriteLossOfPayAuditAsync(
        Guid operationId,
        LeaveEntrySaveRecord record,
        bool success,
        string details,
        CancellationToken cancellationToken)
    {
        await _repository.WriteAuditAsync(new LeaveEntryAuditRecord
        {
            OperationId = operationId,
            PayGroupId = record.PayGroupId,
            EmployeeCode = record.EmployeeCode,
            LeaveTypeId = record.LeaveTypeId,
            LeaveTypeCode = record.LeaveTypeCode,
            FromDate = record.FromDate,
            ToDate = record.ToDate,
            TotalDays = record.TotalDays,
            WageDateFrom = record.WageDateFrom,
            WageDateTo = record.WageDateTo,
            ActionName = record.Id > 0 ? "LossOfPayUpdated" : "LossOfPayCreated",
            ActionBy = record.UserName,
            Success = success,
            Details = details
        }, cancellationToken).ConfigureAwait(false);
    }

    private async Task TryWriteAuditAsync(LeaveEntryAuditRecord audit, CancellationToken cancellationToken)
    {
        try
        {
            await _repository.WriteAuditAsync(audit, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to write leave entry failure audit for {EmployeeCode}", audit.EmployeeCode);
        }
    }

    private static LeaveEntryAuditRecord BuildAudit(
        Guid operationId,
        LeaveEntrySaveRequest request,
        LeaveTypeOption leaveType,
        bool success,
        string details)
    {
        return new LeaveEntryAuditRecord
        {
            OperationId = operationId,
            PayGroupId = request.PayGroupId,
            EmployeeCode = request.EmployeeCode.Trim(),
            LeaveTypeId = request.LeaveTypeId,
            LeaveTypeCode = leaveType.Code,
            FromDate = request.FromDate.Date,
            ToDate = request.ToDate.Date,
            TotalDays = request.TotalDays,
            WageDateFrom = request.FromDate.Date,
            WageDateTo = request.ToDate.Date,
            ActionName = request.Id > 0 ? "LossOfPayUpdateFailed" : "LossOfPayCreateFailed",
            ActionBy = NormalizeUserName(request.UserName),
            Success = success,
            Details = details
        };
    }

    private static LeaveEntryRow Map(LeaveEntryRowRecord record)
    {
        return new LeaveEntryRow
        {
            Id = record.Id,
            Mode = string.Equals(record.Mode, nameof(LeaveEntryMode.LossOfPay), StringComparison.OrdinalIgnoreCase)
                ? LeaveEntryMode.LossOfPay
                : LeaveEntryMode.StandardLeave,
            EmployeeCode = record.EmployeeCode,
            EmployeeName = record.EmployeeName,
            LeaveTypeCode = record.LeaveTypeCode,
            LeaveTypeName = record.LeaveTypeName,
            FromDate = record.FromDate,
            ToDate = record.ToDate,
            TotalDays = record.TotalDays,
            Reason = record.Reason,
            WageDateFrom = record.WageDateFrom,
            WageDateTo = record.WageDateTo
        };
    }

    private static string? NormalizeEmployeeCode(string? employeeCode)
    {
        return string.IsNullOrWhiteSpace(employeeCode) ? null : employeeCode.Trim();
    }

    private static string NormalizeUserName(string? userName)
    {
        return string.IsNullOrWhiteSpace(userName) ? "unknown" : userName.Trim();
    }
}
