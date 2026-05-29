using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class FixedSalaryImportCommitStrategy : IImportCommitStrategy
{
    private readonly IImportStagingService _stagingService;
    private readonly IFixedSalaryImportMetadataService _metadataService;
    private readonly IFixedSalaryImportCommitRepository _commitRepository;

    public FixedSalaryImportCommitStrategy(
        IImportStagingService stagingService,
        IFixedSalaryImportMetadataService metadataService,
        IFixedSalaryImportCommitRepository commitRepository)
    {
        _stagingService = stagingService;
        _metadataService = metadataService;
        _commitRepository = commitRepository;
    }

    public string ImportType => ImportTypes.FixedSalary;

    public async Task<int> CommitAsync(ImportSession session, CancellationToken cancellationToken = default)
    {
        if (!session.PayGroupId.HasValue || !session.WageDateFrom.HasValue || !session.WageDateTo.HasValue)
        {
            throw new AppException("Fixed salary import session is missing pay group or wage period information.");
        }

        var rows = await _stagingService.GetRowsAsync(session.SessionId, cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            throw new AppException("There are no staged rows to commit.");
        }

        if (rows.Any(row => !string.Equals(row.ValidationStatus, "Valid", StringComparison.OrdinalIgnoreCase)))
        {
            throw new AppException("Fix validation errors before committing this import session.");
        }

        var components = await _metadataService.GetImportableComponentsAsync(session.PayGroupId.Value, cancellationToken).ConfigureAwait(false);
        var dataRows = rows.Select(row => new FixedSalaryImportDumpRecord
        {
            SessionId = row.SessionId,
            RowNumber = row.RowNumber,
            EmployeeCode = row.EmployeeCode,
            ComponentCode = row.ComponentCode,
            Amount = row.Amount,
            ValidationStatus = row.ValidationStatus,
            ValidationMessage = row.ValidationMessage
        }).ToList();

        return await _commitRepository.CommitAsync(
            session.PayGroupId.Value,
            session.WageDateFrom.Value,
            session.WageDateTo.Value,
            dataRows,
            components.Select(component => component.ComponentCode).ToList(),
            Guid.NewGuid(),
            cancellationToken).ConfigureAwait(false);
    }
}
