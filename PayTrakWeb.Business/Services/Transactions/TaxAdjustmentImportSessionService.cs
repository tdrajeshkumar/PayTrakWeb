using Microsoft.AspNetCore.Http;
using PayTrakWeb.Business.Abstractions.Transactions;
using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Imports;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Services.Transactions;

public sealed class TaxAdjustmentImportSessionService : ITaxAdjustmentImportSessionService
{
    private readonly IImportOrchestrationService _orchestrationService;
    private readonly IImportFileStorageService _fileStorageService;
    private readonly IImportWorkbookVersionRepository _workbookVersionRepository;

    public TaxAdjustmentImportSessionService(
        IImportOrchestrationService orchestrationService,
        IImportFileStorageService fileStorageService,
        IImportWorkbookVersionRepository workbookVersionRepository)
    {
        _orchestrationService = orchestrationService;
        _fileStorageService = fileStorageService;
        _workbookVersionRepository = workbookVersionRepository;
    }

    public async Task<TaxAdjustmentImportUploadResultDto> StoreWorkbookAsync(
        Guid? sessionId,
        int payGroupId,
        DateTime wageDateFrom,
        DateTime wageDateTo,
        IFormFile file,
        string uploadedBy,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            throw new AppException("Choose a workbook before uploading.");
        }

        var session = await ResolveSessionAsync(sessionId, payGroupId, wageDateFrom, wageDateTo, uploadedBy, cancellationToken).ConfigureAwait(false);
        var filePath = await _fileStorageService.SaveAsync(session.SessionId, file, cancellationToken).ConfigureAwait(false);
        var storedFileName = Path.GetFileName(filePath);

        session.FileName = file.FileName;
        session.StoredFileName = storedFileName;
        session.StoredFilePath = filePath;
        session.WorkflowState = ImportWorkflowState.Uploaded;
        session.PayGroupId = payGroupId;
        session.WageDateFrom = wageDateFrom;
        session.WageDateTo = wageDateTo;

        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);

        var versionRecord = await _workbookVersionRepository.CreateAsync(new ImportWorkbookVersionRecord
        {
            SessionId = session.SessionId,
            OriginalFileName = file.FileName,
            StoredFileName = storedFileName,
            StoredFilePath = filePath,
            UploadedBy = uploadedBy,
            UploadedOn = DateTime.UtcNow,
            IsCommittedVersion = false
        }, cancellationToken).ConfigureAwait(false);

        return new TaxAdjustmentImportUploadResultDto
        {
            SessionId = session.SessionId,
            WorkbookVersionId = versionRecord.VersionId,
            VersionNumber = versionRecord.VersionNumber,
            OriginalFileName = versionRecord.OriginalFileName,
            StoredFileName = versionRecord.StoredFileName,
            StoredFilePath = versionRecord.StoredFilePath
        };
    }

    public async Task MarkCommittedAsync(Guid sessionId, Guid workbookVersionId, CancellationToken cancellationToken = default)
    {
        await _workbookVersionRepository.MarkCommittedAsync(sessionId, workbookVersionId, cancellationToken).ConfigureAwait(false);
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        session.WorkflowState = ImportWorkflowState.Committed;
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ImportSession> ResolveSessionAsync(
        Guid? sessionId,
        int payGroupId,
        DateTime wageDateFrom,
        DateTime wageDateTo,
        string uploadedBy,
        CancellationToken cancellationToken)
    {
        if (sessionId.HasValue && sessionId.Value != Guid.Empty)
        {
            try
            {
                return await _orchestrationService.GetSessionAsync(sessionId.Value, cancellationToken).ConfigureAwait(false);
            }
            catch (AppException)
            {
            }
        }

        return await _orchestrationService.CreateSessionAsync(
            new ImportExecutionContext
            {
                WorkflowName = ImportTypes.TaxAdjustment,
                ChangeMode = ChangeMode.Edit,
                WorkflowFamily = WorkflowFamily.TaxImport,
                WorkspaceHostType = WorkspaceHostType.HybridOperationalWorkspace
            },
            uploadedBy,
            payGroupId,
            wageDateFrom,
            wageDateTo,
            cancellationToken).ConfigureAwait(false);
    }
}
