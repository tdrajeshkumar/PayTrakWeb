using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class ImportStagingService : IImportStagingService
{
    private readonly IFixedSalaryImportStagingRepository _repository;

    public ImportStagingService(IFixedSalaryImportStagingRepository repository)
    {
        _repository = repository;
    }

    public Task StageAsync(Guid sessionId, IReadOnlyCollection<ImportStageRow> rows, CancellationToken cancellationToken = default)
    {
        return _repository.BulkInsertAsync(
            sessionId,
            rows.Select(Map).ToList(),
            cancellationToken);
    }

    public Task ClearStageAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        return _repository.ClearAsync(sessionId, cancellationToken);
    }

    public async Task<IReadOnlyList<ImportStageRow>> GetRowsAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var rows = await _repository.GetBySessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        return rows.Select(Map).ToList();
    }

    private static FixedSalaryImportDumpRecord Map(ImportStageRow row)
    {
        return new FixedSalaryImportDumpRecord
        {
            SessionId = row.SessionId,
            RowNumber = row.RowNumber,
            EmployeeCode = row.EmployeeCode,
            ComponentCode = row.ComponentCode,
            Amount = row.Amount,
            ValidationStatus = row.ValidationStatus,
            ValidationMessage = row.ValidationMessage
        };
    }

    private static ImportStageRow Map(FixedSalaryImportDumpRecord row)
    {
        return new ImportStageRow
        {
            SessionId = row.SessionId,
            RowNumber = row.RowNumber,
            EmployeeCode = row.EmployeeCode,
            ComponentCode = row.ComponentCode,
            Amount = row.Amount,
            ValidationStatus = row.ValidationStatus,
            ValidationMessage = row.ValidationMessage
        };
    }
}
