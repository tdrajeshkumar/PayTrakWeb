using PayTrakWeb.Business.Imports.AdjustmentImports.Abstractions;
using PayTrakWeb.Business.Imports.AdjustmentImports.Metadata;
using PayTrakWeb.Business.Imports.AdjustmentImports.Models;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.AdjustmentImports.Services;

public sealed class AdjustmentImportCommitStrategy : IAdjustmentImportCommitStrategy
{
    private readonly IImportOrchestrationService _orchestrationService;
    private readonly IAdjustmentImportStageRepository _stageRepository;
    private readonly IAdjustmentComponentMetadataProvider _metadataProvider;
    private readonly IAdjustmentImportCommitRepository _commitRepository;

    public AdjustmentImportCommitStrategy(
        IImportOrchestrationService orchestrationService,
        IAdjustmentImportStageRepository stageRepository,
        IAdjustmentComponentMetadataProvider metadataProvider,
        IAdjustmentImportCommitRepository commitRepository)
    {
        _orchestrationService = orchestrationService;
        _stageRepository = stageRepository;
        _metadataProvider = metadataProvider;
        _commitRepository = commitRepository;
    }

    public async Task<int> CommitAsync(
        AdjustmentImportContext context,
        CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(context.SessionId, cancellationToken).ConfigureAwait(false);
        if (!session.WageDateTo.HasValue)
        {
            throw new AppException("Adjustment import session is missing the wage period end date.");
        }

        var stageRows = await _stageRepository.GetBySessionAsync(context.SessionId, cancellationToken).ConfigureAwait(false);
        if (stageRows.Count == 0)
        {
            throw new AppException("There are no staged adjustment rows to commit.");
        }

        if (stageRows.Any(row => !row.IsValid))
        {
            throw new AppException("Fix review conflicts and validation errors before committing this adjustment import session.");
        }

        var components = await _metadataProvider.GetComponentsAsync(context, cancellationToken).ConfigureAwait(false);
        var componentLookup = components.ToDictionary(item => item.ComponentId, item => item, EqualityComparer<int>.Default);

        var commitRows = new List<AdjustmentImportCommitRecord>();
        foreach (var row in stageRows)
        {
            if (!row.ComponentId.HasValue || !componentLookup.TryGetValue(row.ComponentId.Value, out var component))
            {
                throw new AppException($"Unable to resolve staged component '{row.ComponentCode}' during commit.");
            }

            if (!row.Amount.HasValue)
            {
                throw new AppException($"Row {row.RowNumber} is missing an amount and cannot be committed.");
            }

            commitRows.Add(new AdjustmentImportCommitRecord
            {
                EmployeeCode = row.EmployeeCode,
                ComponentDescription = component.ComponentName,
                Amount = row.Amount.Value,
                Remarks = row.Remarks,
                CreatedBy = context.UserName
            });
        }

        return await _commitRepository.CommitAsync(
                context.WageMonth,
                context.WageYear,
                session.WageDateTo.Value.Date,
                commitRows,
                Guid.NewGuid(),
                cancellationToken)
            .ConfigureAwait(false);
    }
}
