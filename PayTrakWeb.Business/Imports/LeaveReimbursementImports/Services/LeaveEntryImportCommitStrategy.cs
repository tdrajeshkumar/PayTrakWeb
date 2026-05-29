using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Abstractions;
using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Models;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Business.Transactions.LeaveEntry.Contracts;
using PayTrakWeb.Business.Transactions.LeaveEntry.Models;
using PayTrakWeb.Data.Abstractions.Imports;

namespace PayTrakWeb.Business.Imports.LeaveReimbursementImports.Services;

public sealed class LeaveEntryImportCommitStrategy : ILeaveReimbursementImportCommitStrategy
{
    private readonly ILeaveEntryWorkspaceService _workspaceService;
    private readonly ILeaveReimbursementImportRepository _repository;

    public LeaveEntryImportCommitStrategy(ILeaveEntryWorkspaceService workspaceService, ILeaveReimbursementImportRepository repository)
    {
        _workspaceService = workspaceService;
        _repository = repository;
    }

    public string ImportType => ImportTypes.LeaveEntry;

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
        var committed = 0;

        foreach (var row in rows.Where(LeaveReimbursementImportWorkflowService.IsValidRow))
        {
            var leaveType = LeaveReimbursementImportWorkflowService.GetRequiredValue(row.Fields, "LEAVE_TYPE", "LEAVE_TYPE");
            var leaveTypeId = leaveTypeMap[leaveType];
            var fromDate = LeaveReimbursementImportWorkflowService.GetDateValue(row.Fields, "FromDate") ?? DateTime.MinValue;
            var toDate = LeaveReimbursementImportWorkflowService.GetDateValue(row.Fields, "ToDate") ?? DateTime.MinValue;
            var existingRows = (await _workspaceService.LoadAsync(
                new LeaveEntryWorkspaceRequest
                {
                    PayGroupId = payGroupId,
                    EmployeeCode = row.EmployeeCode,
                    LeaveTypeId = leaveTypeId
                },
                cancellationToken).ConfigureAwait(false)).Rows;

            var existing = existingRows.FirstOrDefault(item => item.FromDate.Date == fromDate.Date && item.ToDate.Date == toDate.Date);
            await _workspaceService.SaveAsync(new LeaveEntrySaveRequest
            {
                Id = existing?.Id ?? 0,
                PayGroupId = payGroupId,
                EmployeeCode = row.EmployeeCode,
                LeaveTypeId = leaveTypeId,
                CompOffDate = LeaveReimbursementImportWorkflowService.GetDateValue(row.Fields, "CompOffDate"),
                FromDate = fromDate,
                ToDate = toDate,
                TotalDays = LeaveReimbursementImportWorkflowService.GetDecimalValue(row.Fields, "TotalDays"),
                Balance = LeaveReimbursementImportWorkflowService.GetDecimalValue(row.Fields, "Balance"),
                Reason = row.Fields.TryGetValue("Reason", out var reason) ? reason : string.Empty,
                UserName = session.UploadedBy
            }, cancellationToken).ConfigureAwait(false);
            committed++;
        }

        return committed;
    }
}
