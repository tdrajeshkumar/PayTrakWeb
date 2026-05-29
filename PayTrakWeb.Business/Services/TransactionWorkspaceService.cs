using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Dtos.Transactions.Grid;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Services;

public sealed class TransactionWorkspaceService : ITransactionWorkspaceService
{
    private readonly ITransactionModuleResolver _resolver;
    private readonly IEnumerable<ITransactionRetrievalStrategy> _retrievalStrategies;
    private readonly ITransactionGridBuilder _gridBuilder;
    private readonly ILogger<TransactionWorkspaceService> _logger;

    public TransactionWorkspaceService(
        ITransactionModuleResolver resolver,
        IEnumerable<ITransactionRetrievalStrategy> retrievalStrategies,
        ITransactionGridBuilder gridBuilder,
        ILogger<TransactionWorkspaceService> logger)
    {
        _resolver = resolver;
        _retrievalStrategies = retrievalStrategies;
        _gridBuilder = gridBuilder;
        _logger = logger;
    }

    public Task<TransactionWorkspaceDto> BuildWorkspaceAsync(
        TransactionModuleType moduleType,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var configuration = _resolver.Resolve(moduleType);

        return Task.FromResult(new TransactionWorkspaceDto
        {
            Configuration = configuration,
            Filter = BuildDefaultFilter(configuration),
            Employees = [],
            TotalRecords = 0,
            SelectedRecords = 0,
            Grid = new TransactionGridResultDto(),
            HasDirtyRows = false,
            DirtyRowCount = 0,
            GridStateSnapshotJson = "{}",
            WorkflowMode = ResolveWorkflowMode(configuration),
            SupportsInlineEditing = configuration.SupportsInlineEditing,
            SupportsImportWorkflow = configuration.SupportsImportWorkflow,
            SupportsDirectPersistence = configuration.SupportsDirectPersistence
        });
    }

    public async Task<TransactionGridResultDto> LoadGridAsync(
        TransactionModuleType moduleType,
        TransactionFilterDto filter,
        IReadOnlyCollection<string> employeeCodes,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var configuration = TransactionServiceGuard.ResolveModule(_resolver, moduleType);
        TransactionServiceGuard.EnsureSupportsGridRetrieval(configuration);
        TransactionServiceGuard.EnsurePayGroupSelected(filter.PayGroupId);
        TransactionServiceGuard.EnsureWageDatesPresent(filter);

        var normalizedEmployeeCodes = TransactionServiceGuard.NormalizeEmployeeCodes(employeeCodes);
        TransactionServiceGuard.EnsureSelectionEmployees(filter.EntryMode, normalizedEmployeeCodes);

        var strategy = _retrievalStrategies.FirstOrDefault(item => item.CanHandle(configuration))
            ?? throw new AppException($"No transaction retrieval strategy is registered for module '{moduleType}'.");

        var retrievalResult = filter.EntryMode == TransactionEntryMode.Selection
            ? await strategy.RetrieveSelectionAsync(configuration, filter, normalizedEmployeeCodes, cancellationToken)
            : await strategy.RetrieveAllAsync(configuration, filter, cancellationToken);

        _logger.LogInformation(
            "Transaction grid retrieval completed ModuleType={ModuleType} DataSourceKind={DataSourceKind} WorkflowMode={WorkflowMode} SupportsInlineEditing={SupportsInlineEditing} SupportsDirectPersistence={SupportsDirectPersistence} SupportsImportWorkflow={SupportsImportWorkflow} EntryMode={EntryMode} PayGroupId={PayGroupId} RetrievedRows={RetrievedRows}",
            configuration.ModuleType,
            configuration.DataSourceKind,
            ResolveWorkflowMode(configuration),
            configuration.SupportsInlineEditing,
            configuration.SupportsDirectPersistence,
            configuration.SupportsImportWorkflow,
            filter.EntryMode,
            filter.PayGroupId,
            retrievalResult.Rows.Count);

        // TODO Phase 3+: introduce editable cell state and row dirty tracking on top of the metadata-driven grid.
        // TODO Phase 3+: add keyboard navigation, totals/footer rows, import overlays, and virtual scrolling hooks.
        return _gridBuilder.Build(retrievalResult);
    }

    private static string ResolveWorkflowMode(TransactionModuleConfigurationDto configuration)
    {
        return configuration.SupportsDirectPersistence
            ? "Transaction Entry"
            : "Adjustment Review";
    }

    private static TransactionFilterDto BuildDefaultFilter(TransactionModuleConfigurationDto configuration)
    {
        var filter = new TransactionFilterDto
        {
            EntryMode = TransactionEntryMode.All
        };

        if (configuration.DataSourceKind != TransactionDataSourceKind.TaxAdjustmentEntry)
        {
            return filter;
        }

        var today = DateTime.Today;
        var financialYearStart = today.Month >= 4
            ? new DateTime(today.Year, 4, 1)
            : new DateTime(today.Year - 1, 4, 1);

        filter.WageFrom = financialYearStart;
        filter.WageTo = financialYearStart.AddYears(1).AddDays(-1);
        return filter;
    }
}
