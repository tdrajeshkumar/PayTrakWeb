using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Abstractions;
using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Models;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.LeaveReimbursementImports.Services;

public sealed class PreviousYearBalanceImportCommitStrategy : ILeaveReimbursementImportCommitStrategy
{
    private readonly ILeaveReimbursementImportRepository _repository;

    public PreviousYearBalanceImportCommitStrategy(ILeaveReimbursementImportRepository repository)
    {
        _repository = repository;
    }

    public string ImportType => ImportTypes.PreviousYearBalance;

    public async Task<int> CommitAsync(ImportSession session, IReadOnlyList<LeaveReimbursementImportStageRow> rows, CancellationToken cancellationToken = default)
    {
        var reimbursementTypeMap = (await _repository.GetReimbursementTypesAsync(cancellationToken).ConfigureAwait(false))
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
            var reimbursementType = LeaveReimbursementImportWorkflowService.GetRequiredValue(row.Fields, "ReimbursementType", "ReimbursementType");
            await _repository.UpsertPreviousYearBalanceAsync(new PreviousYearBalanceImportRecord
            {
                EmployeeCode = row.EmployeeCode,
                PayGroupId = payGroupId,
                WageDateFrom = wageDateFrom,
                WageDateTo = wageDateTo,
                ReimbursementTypeId = reimbursementTypeMap[reimbursementType],
                PreviousYearBalance = LeaveReimbursementImportWorkflowService.GetDecimalValue(row.Fields, "PrevYearBalance"),
                FinancialYearStart = LeaveReimbursementImportWorkflowService.GetDateValue(row.Fields, "FYStartDate") ?? wageDateFrom,
                FinancialYearEnd = LeaveReimbursementImportWorkflowService.GetDateValue(row.Fields, "FYEndDate") ?? wageDateTo,
                PayDate = LeaveReimbursementImportWorkflowService.GetDateValue(row.Fields, "PayDate")
            }, cancellationToken).ConfigureAwait(false);
            committed++;
        }

        return committed;
    }
}
