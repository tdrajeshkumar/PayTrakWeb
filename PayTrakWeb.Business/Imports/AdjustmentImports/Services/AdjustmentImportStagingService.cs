using Microsoft.Extensions.Logging;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Business.Imports.Services.Validation;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Imports;
using PayTrakWeb.Data.Models.Imports;

namespace PayTrakWeb.Business.Imports.AdjustmentImports.Services;

public sealed class AdjustmentImportStagingService : IAdjustmentImportStagingService
{
    private readonly IImportOrchestrationService _orchestrationService;
    private readonly IImportFileStorageService _fileStorageService;
    private readonly IExcelWorkbookParser _workbookParser;
    private readonly IImportSchemaValidator _schemaValidator;
    private readonly IImportValidationPipeline _validationPipeline;
    private readonly AdjustmentImportValidationContextFactory _contextFactory;
    private readonly IAdjustmentImportStageRepository _stageRepository;
    private readonly ILogger<AdjustmentImportStagingService> _logger;

    public AdjustmentImportStagingService(
        IImportOrchestrationService orchestrationService,
        IImportFileStorageService fileStorageService,
        IExcelWorkbookParser workbookParser,
        IImportSchemaValidator schemaValidator,
        IImportValidationPipeline validationPipeline,
        AdjustmentImportValidationContextFactory contextFactory,
        IAdjustmentImportStageRepository stageRepository,
        ILogger<AdjustmentImportStagingService> logger)
    {
        _orchestrationService = orchestrationService;
        _fileStorageService = fileStorageService;
        _workbookParser = workbookParser;
        _schemaValidator = schemaValidator;
        _validationPipeline = validationPipeline;
        _contextFactory = contextFactory;
        _stageRepository = stageRepository;
        _logger = logger;
    }

    public async Task<Models.AdjustmentImportStageResult> StageAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
        await using var stream = await _fileStorageService.OpenReadAsync(sessionId, cancellationToken).ConfigureAwait(false);
        var workbook = await _workbookParser.ParseAsync(stream, cancellationToken).ConfigureAwait(false);
        var validationContext = await _contextFactory.BuildAsync(session, workbook, cancellationToken).ConfigureAwait(false);
        var schemaResult = await _schemaValidator.ValidateAsync(
                validationContext.Definition,
                workbook,
                validationContext.AllowedHeaders,
                cancellationToken)
            .ConfigureAwait(false);
        var pipelineResult = await _validationPipeline.ValidateAsync(validationContext, cancellationToken).ConfigureAwait(false);

        var stageRows = BuildStageRows(validationContext, schemaResult, pipelineResult);
        if (stageRows.Count == 0)
        {
            throw new AppException("The workbook does not contain any adjustment rows to stage.");
        }

        await _stageRepository.BulkInsertAsync(
            sessionId,
            stageRows.Select(Map).ToList(),
            cancellationToken).ConfigureAwait(false);

        var result = new Models.AdjustmentImportStageResult
        {
            TotalRows = stageRows.Count,
            ValidRows = stageRows.Count(row => row.IsValid),
            InvalidRows = stageRows.Count(row => !row.IsValid)
        };

        _logger.LogInformation(
            "Adjustment import staged. SessionId: {SessionId}, Rows: {Rows}, InvalidRows: {InvalidRows}, ImportType: {ImportType}",
            sessionId,
            result.TotalRows,
            result.InvalidRows,
            validationContext.AdjustmentContext?.ImportType);

        return result;
    }

    private static List<Models.AdjustmentImportStageRow> BuildStageRows(
        ImportValidationContext validationContext,
        ImportValidationResult schemaResult,
        ImportValidationResult pipelineResult)
    {
        var rowIssueLookup = pipelineResult.Issues
            .GroupBy(item => item.RowNumber)
            .ToDictionary(group => group.Key, group => group.Select(item => item.Message).Distinct(StringComparer.OrdinalIgnoreCase).ToList());

        var schemaMessages = schemaResult.Errors.ToList();
        var stageRows = new List<Models.AdjustmentImportStageRow>();

        for (var index = 0; index < validationContext.Workbook.Rows.Count; index++)
        {
            var row = validationContext.Workbook.Rows[index];
            var rowNumber = AdjustmentImportValidationRowHelper.ResolveRowNumber(index);
            var employeeCode = AdjustmentImportValidationRowHelper.GetEmployeeCode(row);
            var componentCode = AdjustmentImportValidationRowHelper.GetComponentCode(row);
            var amount = AdjustmentImportValidationRowHelper.GetAmount(row);
            var remarks = AdjustmentImportValidationRowHelper.GetRemarks(row);

            validationContext.EmployeeLookup.TryGetValue(employeeCode, out var employeeId);
            validationContext.AdjustmentAllowedComponents.TryGetValue(componentCode, out var component);
            rowIssueLookup.TryGetValue(rowNumber, out var rowMessages);

            var messages = new List<string>();
            if (schemaMessages.Count > 0)
            {
                messages.AddRange(schemaMessages);
            }

            if (rowMessages is not null)
            {
                messages.AddRange(rowMessages);
            }

            stageRows.Add(new Models.AdjustmentImportStageRow
            {
                SessionId = validationContext.Session.SessionId,
                RowNumber = rowNumber,
                EmployeeCode = employeeCode,
                EmployeeId = employeeId == 0 ? null : employeeId,
                ComponentCode = componentCode,
                ComponentId = component?.ComponentId,
                Amount = amount,
                Remarks = remarks,
                IsValid = messages.Count == 0,
                ValidationErrors = messages.Count == 0 ? null : string.Join(" ", messages.Distinct(StringComparer.OrdinalIgnoreCase)),
                CreatedOn = DateTime.UtcNow
            });
        }

        return stageRows;
    }

    private static AdjustmentImportStageRecord Map(Models.AdjustmentImportStageRow row)
    {
        return new AdjustmentImportStageRecord
        {
            StageRowId = row.StageRowId,
            SessionId = row.SessionId,
            RowNumber = row.RowNumber,
            EmployeeCode = row.EmployeeCode,
            EmployeeId = row.EmployeeId,
            ComponentCode = row.ComponentCode,
            ComponentId = row.ComponentId,
            Amount = row.Amount,
            Remarks = row.Remarks,
            IsValid = row.IsValid,
            ValidationErrors = row.ValidationErrors,
            CreatedOn = row.CreatedOn
        };
    }
}
