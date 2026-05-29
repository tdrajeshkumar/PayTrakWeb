using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Imports.EmployeeImports.Abstractions;
using PayTrakWeb.Business.Imports.EmployeeImports.Models;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.EmployeeImports.Services;

public sealed class EmployeeOtherInformationImportCommitStrategy : IEmployeeImportCommitStrategy
{
    private readonly IEmployeeService _employeeService;

    public EmployeeOtherInformationImportCommitStrategy(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public string ImportType => ImportTypes.EmployeeOtherInformation;

    public async Task<int> CommitAsync(ImportSession session, IReadOnlyList<EmployeeImportStageRow> rows, CancellationToken cancellationToken = default)
    {
        var committed = 0;
        foreach (var row in rows.Where(EmployeeImportWorkflowService.IsValidRow))
        {
            var existing = await _employeeService.GetByEmployeeCodeAsync(row.EmployeeCode, cancellationToken).ConfigureAwait(false);
            if (existing is null)
            {
                continue;
            }

            var filteredFields = row.Fields
                .Where(item => string.Equals(item.Key, "EmpCode", StringComparison.OrdinalIgnoreCase)
                               || EmployeeImportFieldSets.OtherInformationPatchHeaders.Contains(item.Key))
                .ToDictionary(item => item.Key, item => item.Value, StringComparer.OrdinalIgnoreCase);
            var request = EmployeeImportWorkflowService.BuildSaveRequest(filteredFields, existing);
            await _employeeService.SaveAsync(request, cancellationToken).ConfigureAwait(false);
            committed++;
        }

        return committed;
    }
}
