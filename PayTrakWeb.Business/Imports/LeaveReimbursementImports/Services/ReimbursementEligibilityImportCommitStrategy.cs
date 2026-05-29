using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Abstractions;
using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Models;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.LeaveReimbursementImports.Services;

public sealed class ReimbursementEligibilityImportCommitStrategy : ILeaveReimbursementImportCommitStrategy
{
    private readonly ILeaveReimbursementImportRepository _repository;
    private readonly IEmployeeService _employeeService;

    public ReimbursementEligibilityImportCommitStrategy(ILeaveReimbursementImportRepository repository, IEmployeeService employeeService)
    {
        _repository = repository;
        _employeeService = employeeService;
    }

    public string ImportType => ImportTypes.ReimbursementEligibility;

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
            var employee = await _employeeService.GetByEmployeeCodeAsync(row.EmployeeCode, cancellationToken).ConfigureAwait(false);
            await _repository.UpsertReimbursementEligibilityAsync(new ReimbursementEligibilityImportRecord
            {
                EmployeeCode = row.EmployeeCode,
                PayGroupId = payGroupId,
                WageDateFrom = wageDateFrom,
                WageDateTo = wageDateTo,
                ReimbursementTypeId = reimbursementTypeMap[reimbursementType],
                EffectiveFrom = LeaveReimbursementImportWorkflowService.GetDateValue(row.Fields, "Effective_From") ?? wageDateFrom,
                AnnualEligibility = LeaveReimbursementImportWorkflowService.GetDecimalValue(row.Fields, "Annual_Eligibility"),
                EmployeeName = employee is null ? string.Empty : $"{employee.Personal.FirstName} {employee.Personal.MiddleName} {employee.Personal.LastName}".Trim(),
                PayDate = LeaveReimbursementImportWorkflowService.GetDateValue(row.Fields, "PayDate")
            }, cancellationToken).ConfigureAwait(false);
            committed++;
        }

        return committed;
    }
}
