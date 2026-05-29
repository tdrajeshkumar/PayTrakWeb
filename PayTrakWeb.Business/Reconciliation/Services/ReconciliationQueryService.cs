using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Reconciliation.Contracts;
using PayTrakWeb.Business.Reconciliation.Models;
using PayTrakWeb.Business.Reconciliation.Queries;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Reconciliation;
using PayTrakWeb.Data.Models.Reconciliation;

namespace PayTrakWeb.Business.Reconciliation.Services;

public sealed class ReconciliationQueryService : IReconciliationQueryService
{
    private readonly IReconciliationRepository _repository;
    private readonly ILogger<ReconciliationQueryService> _logger;

    public ReconciliationQueryDiagnostics LastDiagnostics { get; private set; } = new();

    public ReconciliationQueryService(
        IReconciliationRepository repository,
        ILogger<ReconciliationQueryService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<PagedResult<ReconciliationVarianceRow>> QueryAsync(
        ReconciliationQuery query,
        CancellationToken cancellationToken = default)
    {
        EnsureQuery(query);

        var pageNumber = query.PageNumber <= 0 ? 1 : query.PageNumber;
        var pageSize = query.PageSize <= 0 ? 50 : Math.Min(query.PageSize, 250);
        var data = await _repository.QueryAsync(new ReconciliationQueryRecord
        {
            WorkspaceType = (int)query.WorkspaceType,
            PayGroupId = query.PayGroupId,
            WageMonth = query.WageMonth,
            WageYear = query.WageYear,
            EmployeeCode = query.EmployeeCode,
            ComponentCode = query.ComponentCode,
            VarianceThreshold = query.VarianceThreshold,
            ExcludeZeroVariance = query.ExcludeZeroVariance,
            PageNumber = pageNumber,
            PageSize = pageSize
        }, cancellationToken).ConfigureAwait(false);

        LastDiagnostics = new ReconciliationQueryDiagnostics
        {
            RawRows = data.Diagnostics.RawRows,
            NormalizedRows = data.Diagnostics.NormalizedRows,
            ReturnedRows = data.Diagnostics.ReturnedRows,
            ExecutionMilliseconds = data.Diagnostics.ExecutionMilliseconds
        };

        _logger.LogInformation(
            "Reconciliation query completed WorkspaceType={WorkspaceType} PayGroupId={PayGroupId} WageMonth={WageMonth} WageYear={WageYear} PageNumber={PageNumber} PageSize={PageSize} TotalRows={TotalRows} ReturnedRows={ReturnedRows} ExecutionMilliseconds={ExecutionMilliseconds}",
            query.WorkspaceType,
            query.PayGroupId,
            query.WageMonth,
            query.WageYear,
            pageNumber,
            pageSize,
            data.TotalRows,
            LastDiagnostics.ReturnedRows,
            LastDiagnostics.ExecutionMilliseconds);

        return new PagedResult<ReconciliationVarianceRow>
        {
            Rows = data.Rows.Select(row => new ReconciliationVarianceRow
            {
                EmployeeCode = row.EmployeeCode,
                EmployeeName = row.EmployeeName,
                ComponentCode = row.ComponentCode,
                ComponentName = row.ComponentName,
                PreviousAmount = row.PreviousAmount,
                CurrentAmount = row.CurrentAmount,
                VarianceAmount = row.VarianceAmount,
                VariancePercent = row.VariancePercent,
                VarianceReason = row.VarianceReason,
                HasAdjustmentImpact = row.HasAdjustmentImpact
            }).ToList(),
            TotalRows = data.TotalRows,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = data.TotalRows == 0 ? 0 : (int)Math.Ceiling(data.TotalRows / (double)pageSize)
        };
    }

    private static void EnsureQuery(ReconciliationQuery query)
    {
        if (query.PayGroupId <= 0)
        {
            throw new AppException("Select a pay group to review reconciliation variance.");
        }

        if (query.WageMonth is < 1 or > 12 || query.WageYear <= 0)
        {
            throw new AppException("Choose a valid wage month and year.");
        }
    }
}
