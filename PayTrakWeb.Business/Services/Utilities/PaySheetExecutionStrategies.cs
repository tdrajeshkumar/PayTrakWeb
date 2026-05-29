using PayTrakWeb.Business.Abstractions.Common.EmployeeSearch;
using PayTrakWeb.Business.Abstractions.Utilities;
using PayTrakWeb.Business.Dtos.Common.EmployeeSearch;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Utilities;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Business.Services.Utilities;

public sealed class PaySheetExecutionStrategyResolver : IPaySheetExecutionStrategyResolver
{
    private readonly IEnumerable<IPaySheetExecutionStrategy> _strategies;

    public PaySheetExecutionStrategyResolver(IEnumerable<IPaySheetExecutionStrategy> strategies)
    {
        _strategies = strategies;
    }

    public IPaySheetExecutionStrategy Resolve(PaySheetReportDefinition definition)
    {
        return _strategies.FirstOrDefault(strategy => strategy.StrategyKind == definition.StrategyKind)
               ?? throw new AppException("Pay Sheet execution strategy is not configured.");
    }
}

internal static class PaySheetEmployeeScopeCsvResolver
{
    public static async Task<string> ResolveAsync(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        IEmployeeSearchService employeeSearchService,
        CancellationToken cancellationToken)
    {
        if (!definition.RequiresEmployeeScope || context.ScopeMode == EmployeeScopeMode.All)
        {
            return string.Empty;
        }

        var employees = await employeeSearchService.SearchAsync(new EmployeeSearchRequest
        {
            PayGroupId = context.PayGroupId,
            ScopeMode = context.ScopeMode,
            EmployeeCodes = context.EmployeeCodes,
            EmployeeCodesRaw = context.EmployeeCodesRaw,
            FilterKey = context.FilterKey,
            FilterValue = context.FilterValue,
            ActiveOnly = false
        }, cancellationToken).ConfigureAwait(false);

        if (employees.Employees.Count == 0)
        {
            throw new AppException("Employee list is empty for the selected Pay Sheet criteria.");
        }

        return string.Join(",", employees.Employees.Select(item => item.EmployeeCode));
    }
}

public sealed class GridReportStrategy : IPaySheetExecutionStrategy
{
    private readonly IUtilitiesPaySheetReportRepository _repository;
    private readonly IEmployeeSearchService _employeeSearchService;

    public GridReportStrategy(
        IUtilitiesPaySheetReportRepository repository,
        IEmployeeSearchService employeeSearchService)
    {
        _repository = repository;
        _employeeSearchService = employeeSearchService;
    }

    public PaySheetReportStrategyKind StrategyKind => PaySheetReportStrategyKind.GridSingleSheet;

    public async Task<PaySheetExecutionResult> PrepareAsync(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default)
    {
        var data = await ExecuteAsync(definition, context, cancellationToken).ConfigureAwait(false);
        var grid = PaySheetReportExecutionHelpers.ToGrid(data);
        return new PaySheetExecutionResult
        {
            Grid = grid,
            StatusMessage = grid.Rows.Count == 0
                ? "No rows were returned for the selected criteria."
                : $"Loaded {grid.Rows.Count} Pay Sheet row(s)."
        };
    }

    public async Task<PaySheetExecutionResult> ExportAsync(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default)
    {
        var data = await ExecuteAsync(definition, context, cancellationToken).ConfigureAwait(false);
        return new PaySheetExecutionResult
        {
            GeneratedFile = PaySheetReportExecutionHelpers.ToSingleSheetWorkbook(definition, context, data),
            StatusMessage = "Pay Sheet export created successfully."
        };
    }

    private async Task<PaySheetReportDataRecord> ExecuteAsync(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        CancellationToken cancellationToken)
    {
        var employeeCodesCsv = await PaySheetEmployeeScopeCsvResolver
            .ResolveAsync(definition, context, _employeeSearchService, cancellationToken)
            .ConfigureAwait(false);
        var parameters = PaySheetReportExecutionHelpers.BuildParameters(definition, context, employeeCodesCsv);
        return await _repository.ExecuteReportAsync(definition.StoredProcedure!, parameters, cancellationToken).ConfigureAwait(false);
    }
}

public sealed class MultiSheetExcelStrategy : IPaySheetExecutionStrategy
{
    private readonly IUtilitiesPaySheetReportRepository _repository;
    private readonly IEmployeeSearchService _employeeSearchService;

    public MultiSheetExcelStrategy(
        IUtilitiesPaySheetReportRepository repository,
        IEmployeeSearchService employeeSearchService)
    {
        _repository = repository;
        _employeeSearchService = employeeSearchService;
    }

    public PaySheetReportStrategyKind StrategyKind => PaySheetReportStrategyKind.ExportOnlyMultiSheet;

    public Task<PaySheetExecutionResult> PrepareAsync(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default)
    {
        throw new AppException("This report directly supports Excel export. Use Export To Excel.");
    }

    public async Task<PaySheetExecutionResult> ExportAsync(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default)
    {
        var data = await ExecuteAsync(definition, context, cancellationToken).ConfigureAwait(false);
        return new PaySheetExecutionResult
        {
            GeneratedFile = PaySheetReportExecutionHelpers.ToMultiSheetWorkbook(definition, context, data),
            StatusMessage = "Pay Sheet export created successfully."
        };
    }

    private async Task<PaySheetReportDataRecord> ExecuteAsync(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        CancellationToken cancellationToken)
    {
        var employeeCodesCsv = await PaySheetEmployeeScopeCsvResolver
            .ResolveAsync(definition, context, _employeeSearchService, cancellationToken)
            .ConfigureAwait(false);

        var parameters = PaySheetReportExecutionHelpers.BuildParameters(definition, context, employeeCodesCsv);
        return await _repository.ExecuteReportAsync(definition.StoredProcedure!, parameters, cancellationToken).ConfigureAwait(false);
    }
}

public sealed class CsvExportStrategy : IPaySheetExecutionStrategy
{
    private readonly IUtilitiesPaySheetReportRepository _repository;
    private readonly IEmployeeSearchService _employeeSearchService;

    public CsvExportStrategy(
        IUtilitiesPaySheetReportRepository repository,
        IEmployeeSearchService employeeSearchService)
    {
        _repository = repository;
        _employeeSearchService = employeeSearchService;
    }

    public PaySheetReportStrategyKind StrategyKind => PaySheetReportStrategyKind.ExportOnlyCsv;

    public Task<PaySheetExecutionResult> PrepareAsync(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default)
    {
        throw new AppException("This report directly supports CSV export. Use Export To Excel.");
    }

    public async Task<PaySheetExecutionResult> ExportAsync(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default)
    {
        var employeeCodesCsv = await PaySheetEmployeeScopeCsvResolver
            .ResolveAsync(definition, context, _employeeSearchService, cancellationToken)
            .ConfigureAwait(false);

        var parameters = PaySheetReportExecutionHelpers.BuildParameters(
            definition,
            context,
            employeeCodesCsv);
        var data = await _repository.ExecuteReportAsync(definition.StoredProcedure!, parameters, cancellationToken).ConfigureAwait(false);

        return new PaySheetExecutionResult
        {
            GeneratedFile = PaySheetReportExecutionHelpers.ToCsv(definition, context, data),
            StatusMessage = "Pay Sheet CSV export created successfully."
        };
    }
}

public sealed class UnsupportedLegacyReportStrategy : IPaySheetExecutionStrategy
{
    public PaySheetReportStrategyKind StrategyKind => PaySheetReportStrategyKind.Unsupported;

    public Task<PaySheetExecutionResult> PrepareAsync(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default)
    {
        throw BuildException();
    }

    public Task<PaySheetExecutionResult> ExportAsync(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default)
    {
        throw BuildException();
    }

    private static AppException BuildException()
    {
        return new AppException("Selected report currently exists in legacy menu, but execution behavior has not yet been identified.");
    }
}
