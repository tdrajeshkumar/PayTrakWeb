using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Imports.EmployeeImports.Abstractions;
using PayTrakWeb.Business.Imports.EmployeeImports.Models;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.EmployeeImports.Services;

public sealed class ExistingEmployeeImportCommitStrategy : IEmployeeImportCommitStrategy
{
    private readonly IEmployeeService _employeeService;

    public ExistingEmployeeImportCommitStrategy(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public string ImportType => ImportTypes.ExistingEmployee;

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

            var request = EmployeeImportWorkflowService.BuildSaveRequest(row.Fields, existing);
            await _employeeService.SaveAsync(request, cancellationToken).ConfigureAwait(false);
            committed++;
        }

        return committed;
    }
}
