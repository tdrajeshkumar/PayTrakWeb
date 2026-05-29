using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Adjustments.Models;
using PayTrakWeb.Business.Adjustments.Queries;
using PayTrakWeb.Business.Imports.AdjustmentImports;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Adjustments;
using PayTrakWeb.Data.Models.Adjustments;

namespace PayTrakWeb.Business.Adjustments.Services;

public sealed class AdjustmentLedgerQueryService : IAdjustmentLedgerQueryService
{
    private readonly IAdjustmentLedgerRepository _repository;
    private readonly ILogger<AdjustmentLedgerQueryService> _logger;

    public AdjustmentLedgerQueryService(
        IAdjustmentLedgerRepository repository,
        ILogger<AdjustmentLedgerQueryService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<PagedResult<AdjustmentLedgerRow>> QueryAsync(
        AdjustmentLedgerQuery query,
        CancellationToken cancellationToken = default)
    {
        EnsureLedgerQuery(query);

        var pageNumber = query.PageNumber <= 0 ? 1 : query.PageNumber;
        var pageSize = query.PageSize <= 0 ? 50 : Math.Min(query.PageSize, 250);
        var data = await _repository.QueryAsync(new AdjustmentLedgerQueryRecord
        {
            PayGroupId = query.PayGroupId,
            WageMonth = query.WageMonth,
            WageYear = query.WageYear,
            ComponentTypeId = AdjustmentImportTypeMapper.ToComponentTypeId(
                AdjustmentWorkspaceTypeMapper.ToImportAdjustmentType(query.WorkspaceType)),
            EmployeeCode = query.EmployeeCode,
            ComponentCode = query.ComponentCode,
            SourceTypeId = query.SourceType.HasValue ? (int)query.SourceType.Value : null,
            PageNumber = pageNumber,
            PageSize = pageSize
        }, cancellationToken).ConfigureAwait(false);

        _logger.LogInformation(
            "Adjustment ledger query completed PayGroupId={PayGroupId} WageMonth={WageMonth} WageYear={WageYear} PageNumber={PageNumber} PageSize={PageSize} TotalRows={TotalRows}",
            query.PayGroupId,
            query.WageMonth,
            query.WageYear,
            pageNumber,
            pageSize,
            data.TotalRows);

        return new PagedResult<AdjustmentLedgerRow>
        {
            Rows = data.Rows.Select(row => new AdjustmentLedgerRow
            {
                AdjustmentId = row.AdjustmentId,
                EmployeeCode = row.EmployeeCode,
                EmployeeName = row.EmployeeName,
                ComponentCode = row.ComponentCode,
                ComponentName = row.ComponentName,
                Amount = row.Amount,
                Remarks = row.Remarks,
                SourceType = row.SourceTypeId == 2 ? AdjustmentSourceType.Import : AdjustmentSourceType.Manual,
                CreatedBy = row.CreatedBy,
                CreatedOn = row.CreatedOn,
                HasConflict = row.HasConflict,
                ConflictReason = row.ConflictReason
            }).ToList(),
            TotalRows = data.TotalRows,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = data.TotalRows == 0 ? 0 : (int)Math.Ceiling(data.TotalRows / (double)pageSize)
        };
    }

    public async Task<AdjustmentLedgerSummary> GetSummaryAsync(
        AdjustmentLedgerQuery query,
        CancellationToken cancellationToken = default)
    {
        EnsureLedgerQuery(query);

        var data = await _repository.GetSummaryAsync(new AdjustmentLedgerQueryRecord
        {
            PayGroupId = query.PayGroupId,
            WageMonth = query.WageMonth,
            WageYear = query.WageYear,
            ComponentTypeId = AdjustmentImportTypeMapper.ToComponentTypeId(
                AdjustmentWorkspaceTypeMapper.ToImportAdjustmentType(query.WorkspaceType)),
            EmployeeCode = query.EmployeeCode,
            ComponentCode = query.ComponentCode,
            SourceTypeId = query.SourceType.HasValue ? (int)query.SourceType.Value : null,
            PageNumber = 1,
            PageSize = 1
        }, cancellationToken).ConfigureAwait(false);

        return new AdjustmentLedgerSummary
        {
            TotalRows = data.TotalRows,
            ManualRows = data.ManualRows,
            ImportRows = data.ImportRows,
            ManualAmountTotal = data.ManualAmountTotal,
            ImportAmountTotal = data.ImportAmountTotal
        };
    }

    public async Task<PagedResult<AdjustmentEmployeeHistoryRow>> QueryEmployeeHistoryAsync(
        AdjustmentEmployeeHistoryQuery query,
        CancellationToken cancellationToken = default)
    {
        if (query.PayGroupId <= 0)
        {
            throw new AppException("Select a pay group to review employee adjustment history.");
        }

        if (string.IsNullOrWhiteSpace(query.EmployeeCode))
        {
            throw new AppException("Enter an employee code to review adjustment history.");
        }

        var pageNumber = query.PageNumber <= 0 ? 1 : query.PageNumber;
        var pageSize = query.PageSize <= 0 ? 25 : Math.Min(query.PageSize, 100);
        var data = await _repository.QueryEmployeeHistoryAsync(new AdjustmentEmployeeHistoryQueryRecord
        {
            PayGroupId = query.PayGroupId,
            EmployeeCode = query.EmployeeCode.Trim(),
            ComponentTypeId = AdjustmentImportTypeMapper.ToComponentTypeId(
                AdjustmentWorkspaceTypeMapper.ToImportAdjustmentType(query.WorkspaceType)),
            PageNumber = pageNumber,
            PageSize = pageSize
        }, cancellationToken).ConfigureAwait(false);

        return new PagedResult<AdjustmentEmployeeHistoryRow>
        {
            Rows = data.Rows.Select(row => new AdjustmentEmployeeHistoryRow
            {
                AdjustmentId = row.AdjustmentId,
                WageMonth = row.WageMonth,
                WageYear = row.WageYear,
                ComponentCode = row.ComponentCode,
                ComponentName = row.ComponentName,
                Amount = row.Amount,
                Remarks = row.Remarks,
                SourceType = row.SourceTypeId == 2 ? AdjustmentSourceType.Import : AdjustmentSourceType.Manual,
                CreatedBy = row.CreatedBy,
                CreatedOn = row.CreatedOn
            }).ToList(),
            TotalRows = data.TotalRows,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalPages = data.TotalRows == 0 ? 0 : (int)Math.Ceiling(data.TotalRows / (double)pageSize)
        };
    }

    private static void EnsureLedgerQuery(AdjustmentLedgerQuery query)
    {
        if (query.PayGroupId <= 0)
        {
            throw new AppException("Select a pay group to review the adjustment ledger.");
        }

        if (query.WageMonth is < 1 or > 12 || query.WageYear <= 0)
        {
            throw new AppException("Choose a valid wage month and year.");
        }
    }
}
