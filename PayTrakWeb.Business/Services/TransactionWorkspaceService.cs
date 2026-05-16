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

    public TransactionWorkspaceService(
        ITransactionModuleResolver resolver,
        IEnumerable<ITransactionRetrievalStrategy> retrievalStrategies,
        ITransactionGridBuilder gridBuilder)
    {
        _resolver = resolver;
        _retrievalStrategies = retrievalStrategies;
        _gridBuilder = gridBuilder;
    }

    public Task<TransactionWorkspaceDto> BuildWorkspaceAsync(
        TransactionModuleType moduleType,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // TODO Phase 2+: attach dynamic payroll grid metadata and retrieval orchestration here.
        // TODO Phase 2+: introduce editable cells, validation engine, totals calculation, and import/export hooks.
        return Task.FromResult(new TransactionWorkspaceDto
        {
            Configuration = _resolver.Resolve(moduleType),
            Filter = new TransactionFilterDto
            {
                EntryMode = TransactionEntryMode.All
            },
            Employees = [],
            TotalRecords = 0,
            SelectedRecords = 0,
            Grid = new TransactionGridResultDto(),
            HasDirtyRows = false,
            DirtyRowCount = 0,
            GridStateSnapshotJson = "{}"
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
        TransactionServiceGuard.EnsureVariableTableConfigured(configuration);
        TransactionServiceGuard.EnsurePayGroupSelected(filter.PayGroupId);
        TransactionServiceGuard.EnsureWageDatesPresent(filter);

        var normalizedEmployeeCodes = TransactionServiceGuard.NormalizeEmployeeCodes(employeeCodes);
        TransactionServiceGuard.EnsureSelectionEmployees(filter.EntryMode, normalizedEmployeeCodes);

        var strategy = _retrievalStrategies.FirstOrDefault(item => item.CanHandle(configuration))
            ?? throw new AppException($"No transaction retrieval strategy is registered for module '{moduleType}'.");

        var retrievalResult = filter.EntryMode == TransactionEntryMode.Selection
            ? await strategy.RetrieveSelectionAsync(configuration, filter, normalizedEmployeeCodes, cancellationToken)
            : await strategy.RetrieveAllAsync(configuration, filter, cancellationToken);

        // TODO Phase 3+: introduce editable cell state and row dirty tracking on top of the metadata-driven grid.
        // TODO Phase 3+: add keyboard navigation, totals/footer rows, import overlays, and virtual scrolling hooks.
        return _gridBuilder.Build(retrievalResult);
    }
}
