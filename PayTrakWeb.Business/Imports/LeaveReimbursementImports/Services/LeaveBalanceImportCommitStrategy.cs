using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Abstractions;
using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Models;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.LeaveReimbursementImports.Services;

public sealed class LeaveBalanceImportCommitStrategy : ILeaveReimbursementImportCommitStrategy
{
    private readonly ILeaveReimbursementImportRepository _repository;

    public LeaveBalanceImportCommitStrategy(ILeaveReimbursementImportRepository repository)
    {
        _repository = repository;
    }

    public string ImportType => ImportTypes.LeaveBalance;

    public async Task<int> CommitAsync(ImportSession session, IReadOnlyList<LeaveReimbursementImportStageRow> rows, CancellationToken cancellationToken = default)
    {
        var leaveTypeMap = (await _repository.GetLeaveTypesAsync(cancellationToken).ConfigureAwait(false))
            .SelectMany(item => new[]
            {
                new KeyValuePair<string, int>(item.Name, item.Id),
                new KeyValuePair<string, int>(item.Code, item.Id)
            })
            .Where(item => !string.IsNullOrWhiteSpace(item.Key))
            .GroupBy(item => item.Key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First().Value, StringComparer.OrdinalIgnoreCase);
        var payGroupId = session.PayGroupId ?? 0;
        var wageDateFrom = session.WageDateFrom ?? DateTime.MinValue;
        var wageDateTo = session.WageDateTo ?? DateTime.MinValue;
        var committed = 0;

        foreach (var row in rows.Where(LeaveReimbursementImportWorkflowService.IsValidRow))
        {
            var leaveType = LeaveReimbursementImportWorkflowService.GetRequiredValue(row.Fields, "LEAVE_TYPE", "LEAVE_TYPE");
            await _repository.UpsertLeaveBalanceAsync(new LeaveBalanceImportRecord
            {
                EmployeeCode = row.EmployeeCode,
                PayGroupId = payGroupId,
                WageDateFrom = wageDateFrom,
                WageDateTo = wageDateTo,
                LeaveTypeId = leaveTypeMap[leaveType],
                OpeningBalance = LeaveReimbursementImportWorkflowService.GetDecimalValue(row.Fields, "OPBAL"),
                AvailedLeave = LeaveReimbursementImportWorkflowService.GetDecimalValue(row.Fields, "AVAILED_LEAVE"),
                LeaveAdjustment = LeaveReimbursementImportWorkflowService.GetDecimalValue(row.Fields, "LEAVE_ADJUSTMENT"),
                LeaveTaken = LeaveReimbursementImportWorkflowService.GetDecimalValue(row.Fields, "LEAVE_TAKEN"),
                ClosingBalance = LeaveReimbursementImportWorkflowService.GetDecimalValue(row.Fields, "CLBAL"),
                ImportFileName = session.FileName
            }, cancellationToken).ConfigureAwait(false);
            committed++;
        }

        return committed;
    }
}
