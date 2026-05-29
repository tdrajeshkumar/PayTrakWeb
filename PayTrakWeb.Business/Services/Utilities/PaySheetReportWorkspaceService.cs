using PayTrakWeb.Business.Abstractions.Common;
using PayTrakWeb.Business.Abstractions.Common.EmployeeSearch;
using PayTrakWeb.Business.Abstractions.Utilities;
using PayTrakWeb.Business.Dtos.Common.EmployeeSearch;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Utilities;

namespace PayTrakWeb.Business.Services.Utilities;

public sealed class PaySheetReportWorkspaceService : IPaySheetReportWorkspaceService
{
    private const string ArtifactModuleName = "PaySheet";

    private readonly IPaySheetReportDefinitionRegistry _definitionRegistry;
    private readonly IPaySheetExecutionStrategyResolver _strategyResolver;
    private readonly IEmployeeSearchService _employeeSearchService;
    private readonly IUtilitiesPaySheetReportRepository _repository;
    private readonly IGeneratedArtifactService _artifactService;

    public PaySheetReportWorkspaceService(
        IPaySheetReportDefinitionRegistry definitionRegistry,
        IPaySheetExecutionStrategyResolver strategyResolver,
        IEmployeeSearchService employeeSearchService,
        IUtilitiesPaySheetReportRepository repository,
        IGeneratedArtifactService artifactService)
    {
        _definitionRegistry = definitionRegistry;
        _strategyResolver = strategyResolver;
        _employeeSearchService = employeeSearchService;
        _repository = repository;
        _artifactService = artifactService;
    }

    public IReadOnlyList<PaySheetReportDefinition> GetReportDefinitions()
    {
        return _definitionRegistry.GetAll();
    }

    public IReadOnlyList<EmployeeFilterOption> GetFilterOptions()
    {
        return _employeeSearchService.GetFilterOptions();
    }

    public Task<IReadOnlyList<EmployeeFilterValue>> GetFilterValuesAsync(
        string? filterKey,
        CancellationToken cancellationToken = default)
    {
        return _employeeSearchService.GetFilterValuesAsync(filterKey, cancellationToken);
    }

    public async Task<IReadOnlyList<PaySheetLocationOption>> GetPtLocationsAsync(
        CancellationToken cancellationToken = default)
    {
        return (await _repository.GetPtLocationsAsync(cancellationToken).ConfigureAwait(false))
            .Select(item => new PaySheetLocationOption
            {
                Value = item.Label,
                Label = item.Label
            })
            .ToList();
    }

    public Task<EmployeeSearchResult> LoadEmployeesAsync(
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default)
    {
        ValidateBaseContext(context);
        return _employeeSearchService.SearchAsync(ToEmployeeSearchRequest(context), cancellationToken);
    }

    public async Task<PaySheetExecutionResult> PrepareAsync(
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default)
    {
        var definition = ValidateExecutionContext(context, requirePreview: true);
        var strategy = _strategyResolver.Resolve(definition);
        return await strategy.PrepareAsync(definition, context, cancellationToken).ConfigureAwait(false);
    }

    public async Task<PaySheetExecutionResult> ExportAsync(
        PaySheetExecutionContext context,
        CancellationToken cancellationToken = default)
    {
        var definition = ValidateExecutionContext(context, requireExport: true);
        var strategy = _strategyResolver.Resolve(definition);
        var result = await strategy.ExportAsync(definition, context, cancellationToken).ConfigureAwait(false);

        if (result.GeneratedFile is null)
        {
            return result;
        }

        var artifact = await _artifactService.SaveAsync(
            ArtifactModuleName,
            ResolveSessionId(context),
            result.GeneratedFile.FileName,
            result.GeneratedFile.ContentType,
            result.GeneratedFile.Content,
            cancellationToken).ConfigureAwait(false);

        return new PaySheetExecutionResult
        {
            Grid = result.Grid,
            GeneratedFile = result.GeneratedFile,
            Artifact = artifact,
            StatusMessage = result.StatusMessage
        };
    }

    private PaySheetReportDefinition ValidateExecutionContext(
        PaySheetExecutionContext context,
        bool requirePreview = false,
        bool requireExport = false)
    {
        ValidateBaseContext(context);
        var definition = _definitionRegistry.GetByKey(context.ReportKey);

        if (definition.AvailabilityStatus == PaySheetReportAvailabilityStatus.LegacyPlaceholder)
        {
            throw new AppException("Selected report currently exists in legacy menu, but execution behavior has not yet been identified.");
        }

        if (requirePreview && !definition.SupportsPreview)
        {
            throw new AppException("This report directly supports export. Use Export To Excel.");
        }

        if (requireExport && !definition.SupportsExport)
        {
            throw new AppException("This report does not have an identified export behavior yet.");
        }

        if (definition.RequiresYear && context.WageYear is < 2000 or > 2100)
        {
            throw new AppException("Select a valid year.");
        }

        if (definition.RequiresMonth && context.WageMonth is < 1 or > 12)
        {
            throw new AppException("Select a valid period.");
        }

        if (definition.RequiresPtLocation && string.IsNullOrWhiteSpace(context.PtLocation))
        {
            throw new AppException("Select Location for PT Location Statewise report.");
        }

        return definition;
    }

    private static void ValidateBaseContext(PaySheetExecutionContext context)
    {
        if (context.PayGroupId <= 0)
        {
            throw new AppException("Select pay group.");
        }
    }

    private static EmployeeSearchRequest ToEmployeeSearchRequest(PaySheetExecutionContext context)
    {
        return new EmployeeSearchRequest
        {
            PayGroupId = context.PayGroupId,
            ScopeMode = context.ScopeMode,
            EmployeeCodes = context.EmployeeCodes,
            EmployeeCodesRaw = context.EmployeeCodesRaw,
            FilterKey = context.FilterKey,
            FilterValue = context.FilterValue,
            ActiveOnly = false
        };
    }

    private static string ResolveSessionId(PaySheetExecutionContext context)
    {
        if (!string.IsNullOrWhiteSpace(context.SessionId))
        {
            return context.SessionId;
        }

        return string.IsNullOrWhiteSpace(context.UserId)
            ? "anonymous"
            : context.UserId;
    }
}
