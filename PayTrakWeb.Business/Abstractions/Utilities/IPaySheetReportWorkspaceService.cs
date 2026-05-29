using PayTrakWeb.Business.Dtos.Common.EmployeeSearch;
using PayTrakWeb.Business.Dtos.Utilities;

namespace PayTrakWeb.Business.Abstractions.Utilities;

public interface IPaySheetReportWorkspaceService
{
    IReadOnlyList<PaySheetReportDefinition> GetReportDefinitions();

    IReadOnlyList<EmployeeFilterOption> GetFilterOptions();

    Task<IReadOnlyList<EmployeeFilterValue>> GetFilterValuesAsync(
        string? filterKey,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PaySheetLocationOption>> GetPtLocationsAsync(
        CancellationToken cancellationToken = default);

    Task<EmployeeSearchResult> LoadEmployeesAsync(
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default);

    Task<PaySheetExecutionResult> PrepareAsync(
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default);

    Task<PaySheetExecutionResult> ExportAsync(
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default);
}
