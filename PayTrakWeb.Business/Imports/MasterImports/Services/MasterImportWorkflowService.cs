using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PayTrakWeb.Business.Imports;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.Enums;
using PayTrakWeb.Business.Imports.MasterImports.Abstractions;
using PayTrakWeb.Business.Imports.MasterImports.Models;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Configuration;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.MasterImports.Services;

public sealed class MasterImportWorkflowService : IMasterImportWorkflowService
{
    private static readonly IReadOnlyList<MasterImportContextDefinition> Definitions =
    [
        CreateDefinition("BANK", "Bank", "BankMasterImport", "BankMaster", "MasterData.CodeName", "MasterImport.Bank"),
        CreateDefinition("CATEGORY", "Category", "CategoryMasterImport", "CategoryMaster", "MasterData.CodeName", "MasterImport.Category"),
        CreateDefinition("COSTCENTRE", "Cost Centre", "CostCentreMasterImport", "CostCentreMaster", "MasterData.CodeName", "MasterImport.CostCentre"),
        CreateDefinition("DEPARTMENT", "Department", "DepartmentMasterImport", "DepartmentMaster", "MasterData.CodeName", "MasterImport.Department"),
        CreateDefinition("DESIGNATION", "Designation", "DesignationMasterImport", "DesignationMaster", "MasterData.CodeName", "MasterImport.Designation"),
        CreateDefinition("DIVISION", "Division", "DivisionMasterImport", "DivisionMaster", "MasterData.CodeName", "MasterImport.Division"),
        CreateDefinition("GRADE", "Grade", "GradeMasterImport", "GradeMaster", "MasterData.CodeName", "MasterImport.Grade"),
        CreateDefinition("TDS LOCATION", "TDS Location", "TdsLocationMasterImport", "TDSLocationMaster", "MasterData.CodeName", "MasterImport.TdsLocation"),
        CreateDefinition("LEVEL", "Level", "LevelMasterImport", "LevelMaster", "MasterData.CodeName", "MasterImport.Level"),
        CreateDefinition("LOCATION", "Location", "LocationMasterImport", "locationMaster", "MasterData.CodeName", "MasterImport.Location"),
        CreateDefinition("PAYMODE", "Pay Mode", "PayModeMasterImport", "PayModeMaster", "MasterData.CodeName", "MasterImport.PayMode"),
        CreateDefinition("PROCESS STATUS", "Process Status", "ProcessStatusMasterImport", "ProcessStatusMaster", "MasterData.CodeName", "MasterImport.ProcessStatus")
    ];

    private readonly IImportOrchestrationService _orchestrationService;
    private readonly IImportFileStorageService _fileStorageService;
    private readonly IExcelWorkbookParser _workbookParser;
    private readonly IImportWorkflowGuard _workflowGuard;
    private readonly IImportWorkflowDefinitionRepository _workflowDefinitionRepository;
    private readonly IMasterImportSessionContextRepository _contextRepository;
    private readonly IMasterImportStageRepository _stageRepository;
    private readonly IMasterImportCommitRepository _commitRepository;
    private readonly IImportAuditRepository _auditRepository;
    private readonly ImportProcessingOptions _processingOptions;
    private readonly ILogger<MasterImportWorkflowService> _logger;

    public MasterImportWorkflowService(
        IImportOrchestrationService orchestrationService,
        IImportFileStorageService fileStorageService,
        IExcelWorkbookParser workbookParser,
        IImportWorkflowGuard workflowGuard,
        IImportWorkflowDefinitionRepository workflowDefinitionRepository,
        IMasterImportSessionContextRepository contextRepository,
        IMasterImportStageRepository stageRepository,
        IMasterImportCommitRepository commitRepository,
        IImportAuditRepository auditRepository,
        IOptions<ImportProcessingOptions> processingOptions,
        ILogger<MasterImportWorkflowService> logger)
    {
        _orchestrationService = orchestrationService;
        _fileStorageService = fileStorageService;
        _workbookParser = workbookParser;
        _workflowGuard = workflowGuard;
        _workflowDefinitionRepository = workflowDefinitionRepository;
        _contextRepository = contextRepository;
        _stageRepository = stageRepository;
        _commitRepository = commitRepository;
        _auditRepository = auditRepository;
        _processingOptions = processingOptions.Value;
        _logger = logger;
    }

    public async Task<ImportSessionDto> CreateSessionAsync(string masterName, string uploadedBy, CancellationToken cancellationToken = default)
    {
        var definition = ResolveDefinition(masterName);
        var mapping = await ResolveActiveMappingAsync(definition.WorkflowName, cancellationToken).ConfigureAwait(false);
        var existingSessionId = await _contextRepository.GetLatestOpenSessionIdAsync(definition.MasterName, uploadedBy, cancellationToken).ConfigureAwait(false);
        if (existingSessionId.HasValue)
        {
            var existingSession = await _orchestrationService.GetSessionAsync(existingSessionId.Value, cancellationToken).ConfigureAwait(false);
            await WriteAuditAsync(existingSession, "ReuseSession", $"Existing open session reused for {definition.DisplayName}.", cancellationToken).ConfigureAwait(false);
            return MapSession(existingSession);
        }

        var session = await _orchestrationService.CreateSessionAsync(
            new ImportExecutionContext
            {
                WorkflowName = ImportTypes.MasterImport,
                WorkflowFamily = WorkflowFamily.MasterImport,
                ChangeMode = ChangeMode.Insert,
                WorkspaceHostType = WorkspaceHostType.PureImportWorkspace
            },
            uploadedBy,
            null,
            null,
            null,
            cancellationToken).ConfigureAwait(false);

        await _contextRepository.SaveAsync(new MasterImportSessionContextRecord
        {
            SessionId = session.SessionId,
            MasterName = definition.MasterName,
            DisplayName = definition.DisplayName,
            WorkflowName = definition.WorkflowName,
            SheetName = mapping.SheetName,
            TargetTableName = definition.TargetTableName,
            ValidationProfile = definition.ValidationProfile,
            CommitStrategy = definition.CommitStrategy,
            SchemaDefinition = definition.SchemaDefinition,
            UploadedBy = uploadedBy,
            CreatedOnUtc = DateTime.UtcNow
        }, cancellationToken).ConfigureAwait(false);

        await WriteAuditAsync(session, "CreateSession", $"Master import session created for {definition.DisplayName} using sheet '{mapping.SheetName}'.", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    public async Task<ImportSessionDto> UploadAsync(Guid sessionId, IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            throw new AppException("Select an Excel workbook to upload.");
        }

        if (file.Length > _processingOptions.MaxUploadFileBytes)
        {
            throw new AppException($"The uploaded workbook exceeds the maximum supported file size of {_processingOptions.MaxUploadFileBytes} bytes.");
        }

        if (!string.Equals(Path.GetExtension(file.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
        {
            throw new AppException("Only .xlsx workbooks are supported for master import.");
        }

        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        _workflowGuard.EnsureOperationAllowed(session, "Upload");
        _workflowGuard.EnsureCanTransition(session.WorkflowState, ImportWorkflowState.Uploaded);
        var filePath = await _fileStorageService.SaveAsync(sessionId, file, cancellationToken).ConfigureAwait(false);
        session.FileName = file.FileName;
        session.StoredFileName = file.FileName;
        session.StoredFilePath = filePath;
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Uploaded, cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "Upload", $"Workbook '{file.FileName}' uploaded ({file.Length} bytes).", cancellationToken).ConfigureAwait(false);
        return MapSession(session);
    }

    public async Task<MasterImportReviewResult> ImportDumpAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var startedAtUtc = DateTime.UtcNow;
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        _workflowGuard.EnsureOperationAllowed(session, "ImportDump");
        if (session.WorkflowState == ImportWorkflowState.Draft)
        {
            throw new AppException("Upload a workbook before importing dump rows.");
        }

        var context = await GetContextAsync(sessionId, cancellationToken).ConfigureAwait(false);
        var workbook = await ReadWorkbookAsync(sessionId, context.SheetName, cancellationToken).ConfigureAwait(false);
        var schemaErrors = ValidateSchema(workbook);
        var existingShortNames = await _commitRepository.GetExistingShortNamesAsync(context.TargetTableName, cancellationToken).ConfigureAwait(false);
        var existingNames = await _commitRepository.GetExistingNamesAsync(context.TargetTableName, cancellationToken).ConfigureAwait(false);
        var stageRows = BuildStageRows(sessionId, context, workbook, existingShortNames, existingNames, schemaErrors);

        await _stageRepository.ReplaceAsync(sessionId, stageRows.Select(Map).ToList(), cancellationToken).ConfigureAwait(false);

        session.TotalRows = stageRows.Count;
        session.ValidRows = stageRows.Count(item => item.IsValid);
        session.InvalidRows = stageRows.Count(item => !item.IsValid);
        session.HasDuplicates = stageRows.Any(item => item.ValidationErrors.Any(error => error.Contains("duplicate", StringComparison.OrdinalIgnoreCase)));
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);

        if (session.WorkflowState == ImportWorkflowState.Uploaded)
        {
            session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.SchemaValidated, cancellationToken).ConfigureAwait(false);
        }

        if (session.WorkflowState == ImportWorkflowState.SchemaValidated)
        {
            session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Staged, cancellationToken).ConfigureAwait(false);
        }

        session = await _orchestrationService.AdvanceStateAsync(
            sessionId,
            session.ValidRows > 0 ? ImportWorkflowState.ReadyForCommit : ImportWorkflowState.AwaitingReview,
            cancellationToken).ConfigureAwait(false);

        await WriteAuditAsync(session, "ImportDump", $"Imported dump rows. Total={session.TotalRows}, Valid={session.ValidRows}, Errors={session.InvalidRows}.", cancellationToken).ConfigureAwait(false);
        return await BuildReviewResultAsync(session, context, startedAtUtc, cancellationToken).ConfigureAwait(false);
    }

    public async Task<MasterImportReviewResult> GetReviewAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        var context = await GetContextAsync(sessionId, cancellationToken).ConfigureAwait(false);
        return await BuildReviewResultAsync(session, context, session.UploadedOn, cancellationToken).ConfigureAwait(false);
    }

    public async Task<MasterImportReviewResult> CommitAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var startedAtUtc = DateTime.UtcNow;
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        _workflowGuard.EnsureOperationAllowed(session, "Commit");
        if (session.WorkflowState != ImportWorkflowState.ReadyForCommit)
        {
            throw new AppException($"Import Masters is not allowed when the session is '{session.WorkflowState}'.");
        }

        var context = await GetContextAsync(sessionId, cancellationToken).ConfigureAwait(false);
        var stagedRows = (await _stageRepository.GetBySessionAsync(sessionId, cancellationToken).ConfigureAwait(false))
            .Where(item => item.IsValid && !item.IsCommitted)
            .ToList();

        if (stagedRows.Count == 0)
        {
            throw new AppException("There are no valid staged rows to import.");
        }

        session.ProcessingNode = Environment.MachineName;
        session.ProcessingStartedOn = DateTime.UtcNow;
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);

        var insertedRows = await _commitRepository.CommitAsync(
            context.TargetTableName,
            stagedRows.Select(item => (item.ShortName, item.Name)).ToList(),
            cancellationToken).ConfigureAwait(false);

        await _stageRepository.MarkCommittedAsync(sessionId, cancellationToken).ConfigureAwait(false);
        session.ProcessingNode = null;
        session.ProcessingStartedOn = null;
        await _orchestrationService.UpdateSessionAsync(session, cancellationToken).ConfigureAwait(false);
        session = await _orchestrationService.AdvanceStateAsync(sessionId, ImportWorkflowState.Committed, cancellationToken).ConfigureAwait(false);
        await WriteAuditAsync(session, "ImportMasters", $"Imported {insertedRows} valid rows into {context.TargetTableName}. Skipped rows={session.InvalidRows}.", cancellationToken).ConfigureAwait(false);

        return await BuildReviewResultAsync(session, context, startedAtUtc, cancellationToken).ConfigureAwait(false);
    }

    public async Task<FileContentResultModel> DownloadLogAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var context = await GetContextAsync(sessionId, cancellationToken).ConfigureAwait(false);
        var auditRows = await _auditRepository.GetBySessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        var builder = new StringBuilder();
        builder.AppendLine($"Master Import Log - {context.DisplayName}");
        builder.AppendLine($"Session: {sessionId}");
        builder.AppendLine();
        foreach (var row in auditRows)
        {
            builder.AppendLine($"{row.ActionOn:u} [{row.ActionName}] {row.Details}");
        }

        return new FileContentResultModel
        {
            FileName = $"{context.MasterName.Replace(' ', '_')}_{sessionId:N}_import-log.txt",
            Content = Encoding.UTF8.GetBytes(builder.ToString())
        };
    }

    private async Task<MasterImportReviewResult> BuildReviewResultAsync(
        ImportSession session,
        MasterImportSessionContext context,
        DateTime startedAtUtc,
        CancellationToken cancellationToken)
    {
        var rows = (await _stageRepository.GetBySessionAsync(session.SessionId, cancellationToken).ConfigureAwait(false)).Select(Map).ToList();
        var auditRows = await _auditRepository.GetBySessionAsync(session.SessionId, cancellationToken).ConfigureAwait(false);

        return new MasterImportReviewResult
        {
            Session = session,
            Context = context,
            Rows = rows,
            ActivityLog = auditRows,
            Summary = new MasterImportExecutionSummary
            {
                TotalRows = session.TotalRows,
                ValidRows = session.ValidRows,
                ErrorRows = session.InvalidRows,
                SkippedRows = session.InvalidRows,
                InsertedRows = rows.Count(item => item.IsCommitted),
                StartedAtUtc = startedAtUtc,
                EndedAtUtc = DateTime.UtcNow
            }
        };
    }

    private async Task<MasterImportSessionContext> GetContextAsync(Guid sessionId, CancellationToken cancellationToken)
    {
        var context = await _contextRepository.GetAsync(sessionId, cancellationToken).ConfigureAwait(false)
                      ?? throw new AppException("Master import context was not found for this session.");
        return new MasterImportSessionContext
        {
            SessionId = context.SessionId,
            MasterName = context.MasterName,
            DisplayName = context.DisplayName,
            WorkflowName = context.WorkflowName,
            SheetName = context.SheetName,
            TargetTableName = context.TargetTableName,
            ValidationProfile = context.ValidationProfile,
            CommitStrategy = context.CommitStrategy,
            SchemaDefinition = context.SchemaDefinition,
            UploadedBy = context.UploadedBy,
            CreatedOnUtc = context.CreatedOnUtc
        };
    }

    private async Task<ImportWorkbookResult> ReadWorkbookAsync(Guid sessionId, string sheetName, CancellationToken cancellationToken)
    {
        await using var stream = await _fileStorageService.OpenReadAsync(sessionId, cancellationToken).ConfigureAwait(false);
        return await _workbookParser.ParseWorksheetAsync(stream, sheetName, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ImportWorkflowDefinitionRecord> ResolveActiveMappingAsync(string workflowName, CancellationToken cancellationToken)
    {
        var mapping = (await _workflowDefinitionRepository.GetAllAsync(cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(item => item.IsEnabled && string.Equals(item.WorkflowName, workflowName, StringComparison.OrdinalIgnoreCase));

        if (mapping is null || string.IsNullOrWhiteSpace(mapping.SheetName))
        {
            throw new AppException($"Workflow '{workflowName}' does not have an active sheet mapping. Register it first in Master Screen Mapping.");
        }

        return mapping;
    }

    private Task WriteAuditAsync(ImportSession session, string actionName, string details, CancellationToken cancellationToken)
    {
        return _auditRepository.WriteAsync(new ImportAuditEntry
        {
            SessionId = session.SessionId,
            ImportType = session.ImportType,
            WorkflowState = (int)session.WorkflowState,
            ActionName = actionName,
            ActionBy = session.UploadedBy,
            Details = details
        }, cancellationToken);
    }

    private static List<string> ValidateSchema(ImportWorkbookResult workbook)
    {
        var headers = workbook.Headers
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Select(item => item.Trim())
            .ToList();
        var errors = new List<string>();

        if (!headers.Any(item => string.Equals(item, "ShortName", StringComparison.OrdinalIgnoreCase)))
        {
            errors.Add("Required header 'ShortName' is missing.");
        }

        if (!headers.Any(item => string.Equals(item, "Name", StringComparison.OrdinalIgnoreCase)))
        {
            errors.Add("Required header 'Name' is missing.");
        }

        var allowedHeaders = new HashSet<string>(["ShortName", "Name"], StringComparer.OrdinalIgnoreCase);
        foreach (var header in headers.Where(item => !allowedHeaders.Contains(item)))
        {
            errors.Add($"Header '{header}' is not valid for this master import.");
        }

        if (headers.Count < 2)
        {
            errors.Add("At least two columns are required for master import.");
        }

        return errors;
    }

    private static List<MasterImportStageRow> BuildStageRows(
        Guid sessionId,
        MasterImportSessionContext context,
        ImportWorkbookResult workbook,
        IReadOnlySet<string> existingShortNames,
        IReadOnlySet<string> existingNames,
        IReadOnlyCollection<string> schemaErrors)
    {
        var shortNameSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var nameSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var rows = new List<MasterImportStageRow>();

        for (var index = 0; index < workbook.Rows.Count; index++)
        {
            var row = workbook.Rows[index];
            var shortName = Convert.ToString(row.GetValueOrDefault("ShortName"))?.Trim() ?? string.Empty;
            var name = Convert.ToString(row.GetValueOrDefault("Name"))?.Trim() ?? string.Empty;
            var errors = new List<string>(schemaErrors);

            if (string.IsNullOrWhiteSpace(shortName))
            {
                errors.Add("ShortName is required.");
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                errors.Add("Name is required.");
            }

            if (!string.IsNullOrWhiteSpace(shortName) && !shortNameSeen.Add(shortName))
            {
                errors.Add($"Duplicate ShortName '{shortName}' found in the workbook.");
            }

            if (!string.IsNullOrWhiteSpace(name) && !nameSeen.Add(name))
            {
                errors.Add($"Duplicate Name '{name}' found in the workbook.");
            }

            if (!string.IsNullOrWhiteSpace(shortName) && existingShortNames.Contains(shortName))
            {
                errors.Add($"ShortName '{shortName}' already exists in the target master.");
            }

            if (!string.IsNullOrWhiteSpace(name) && existingNames.Contains(name))
            {
                errors.Add($"Name '{name}' already exists in the target master.");
            }

            rows.Add(new MasterImportStageRow
            {
                SessionId = sessionId,
                MasterName = context.MasterName,
                WorkflowName = context.WorkflowName,
                SheetName = context.SheetName,
                RowNumber = index + 2,
                ShortName = shortName,
                Name = name,
                ValidationErrors = errors.Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
                IsValid = errors.Count == 0,
                IsCommitted = false
            });
        }

        return rows;
    }

    private static MasterImportContextDefinition ResolveDefinition(string masterName)
    {
        return Definitions.FirstOrDefault(item => string.Equals(item.MasterName, masterName?.Trim(), StringComparison.OrdinalIgnoreCase))
               ?? throw new AppException($"Master '{masterName}' is not registered for master import.");
    }

    private static ImportSessionDto MapSession(ImportSession session)
    {
        return new ImportSessionDto
        {
            SessionId = session.SessionId,
            ImportType = session.ImportType,
            FileName = session.FileName,
            WorkflowFamily = session.WorkflowFamily,
            ChangeMode = session.ChangeMode,
            WorkspaceHostType = session.WorkspaceHostType,
            WorkflowState = session.WorkflowState,
            TotalRows = session.TotalRows,
            ValidRows = session.ValidRows,
            InvalidRows = session.InvalidRows,
            HasDuplicates = session.HasDuplicates,
            PayGroupId = session.PayGroupId,
            WageDateFrom = session.WageDateFrom,
            WageDateTo = session.WageDateTo,
            IsBackgroundExecutionEnabled = session.IsBackgroundExecutionEnabled,
            ProcessingNode = session.ProcessingNode,
            ProcessingStartedOn = session.ProcessingStartedOn
        };
    }

    private static MasterImportStageRecord Map(MasterImportStageRow row)
    {
        return new MasterImportStageRecord
        {
            SessionId = row.SessionId,
            MasterName = row.MasterName,
            WorkflowName = row.WorkflowName,
            SheetName = row.SheetName,
            RowNumber = row.RowNumber,
            ShortName = row.ShortName,
            Name = row.Name,
            IsValid = row.IsValid,
            ValidationErrors = string.Join(Environment.NewLine, row.ValidationErrors),
            IsCommitted = row.IsCommitted
        };
    }

    private static MasterImportStageRow Map(MasterImportStageRecord row)
    {
        return new MasterImportStageRow
        {
            SessionId = row.SessionId,
            MasterName = row.MasterName,
            WorkflowName = row.WorkflowName,
            SheetName = row.SheetName,
            RowNumber = row.RowNumber,
            ShortName = row.ShortName,
            Name = row.Name,
            IsValid = row.IsValid,
            ValidationErrors = string.IsNullOrWhiteSpace(row.ValidationErrors)
                ? []
                : row.ValidationErrors.Split([Environment.NewLine], StringSplitOptions.RemoveEmptyEntries).ToList(),
            IsCommitted = row.IsCommitted
        };
    }

    private static MasterImportContextDefinition CreateDefinition(string masterName, string displayName, string workflowName, string targetTableName, string validationProfile, string commitStrategy)
    {
        return new MasterImportContextDefinition
        {
            MasterName = masterName,
            DisplayName = displayName,
            WorkflowName = workflowName,
            TargetTableName = targetTableName,
            ValidationProfile = validationProfile,
            CommitStrategy = commitStrategy
        };
    }
}
