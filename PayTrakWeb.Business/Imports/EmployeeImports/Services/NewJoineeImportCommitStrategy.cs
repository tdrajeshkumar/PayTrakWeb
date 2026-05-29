using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Imports.EmployeeImports.Abstractions;
using PayTrakWeb.Business.Imports.EmployeeImports.Models;
using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.EmployeeImports.Services;

public sealed class NewJoineeImportCommitStrategy : IEmployeeImportCommitStrategy
{
    private readonly IEmployeeService _employeeService;

    public NewJoineeImportCommitStrategy(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public string ImportType => ImportTypes.NewJoinee;

    public async Task<int> CommitAsync(ImportSession session, IReadOnlyList<EmployeeImportStageRow> rows, CancellationToken cancellationToken = default)
    {
        var committed = 0;
        foreach (var row in rows.Where(EmployeeImportWorkflowService.IsValidRow))
        {
            var request = EmployeeImportWorkflowService.BuildSaveRequest(row.Fields, null);
            await _employeeService.SaveAsync(request, cancellationToken).ConfigureAwait(false);
            committed++;
        }

        return committed;
    }
}
