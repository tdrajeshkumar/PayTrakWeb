using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Imports;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Imports;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
public sealed class ImportController : Controller
{
    private readonly IFixedSalaryImportWorkflowService _workflowService;
    private readonly IImportOrchestrationService _orchestrationService;
    private readonly IImportSessionRecoveryService _recoveryService;
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<ImportController> _logger;

    public ImportController(
        IFixedSalaryImportWorkflowService workflowService,
        IImportOrchestrationService orchestrationService,
        IImportSessionRecoveryService recoveryService,
        IPayGroupService payGroupService,
        ILogger<ImportController> logger)
    {
        _workflowService = workflowService;
        _orchestrationService = orchestrationService;
        _recoveryService = recoveryService;
        _payGroupService = payGroupService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var payGroups = await _payGroupService.GetAllAsync().ConfigureAwait(false);
        var model = new ImportWorkspaceViewModel
        {
            Title = "Fixed Salary Import",
            Section = "Import",
            PayGroups = payGroups.Select(item => new TransactionPayGroupOptionViewModel
            {
                Id = item.Id,
                Name = item.ShortName,
                ShortName = item.ShortName
            }).ToList()
        };

        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSession([FromBody] CreateImportSessionRequestViewModel request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.CreateSessionAsync(new CreateImportSessionRequestDto
            {
                ImportType = string.IsNullOrWhiteSpace(request.ImportType) ? ImportTypes.FixedSalary : request.ImportType,
                PayGroupId = request.PayGroupId,
                WageDateFrom = request.WageDateFrom,
                WageDateTo = request.WageDateTo,
                UploadedBy = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown"
            }, cancellationToken).ConfigureAwait(false);

            return Json(new OperationResultDto<ImportSessionDto>
            {
                Success = true,
                Message = "Import session created.",
                Data = result
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import session creation failed.");
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to create import session."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(Guid sessionId, IFormFile file, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.UploadAsync(sessionId, file, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto>
            {
                Success = true,
                Message = "Workbook uploaded successfully.",
                Data = result
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import upload failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to upload the workbook."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Validate([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.ValidateAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportValidationResponseDto>
            {
                Success = true,
                Message = "Import validation completed.",
                Data = result
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import validation failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to validate the workbook."
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Stage([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.StageAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto>
            {
                Success = true,
                Message = "Import rows staged successfully.",
                Data = result
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import staging failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to stage the workbook rows."
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Review(Guid id, string filter = "all", CancellationToken cancellationToken = default)
    {
        var review = await _workflowService.GetReviewAsync(id, cancellationToken).ConfigureAwait(false);
        var filteredRows = ApplyReviewFilter(review.Rows, filter);
        var model = new ImportReviewViewModel
        {
            Title = "Fixed Salary Import Review",
            Section = "Import",
            Session = MapSession(review.Session),
            Rows = filteredRows,
            TotalStagedRows = review.Rows.Count,
            InvalidStageRows = review.Rows.Count(item => !string.Equals(item.ValidationStatus, "Valid", StringComparison.OrdinalIgnoreCase)),
            DuplicateStageRows = review.Rows.Count(item => item.IsDuplicate),
            CurrentFilter = filter
        };

        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpGet("Import/Session/{sessionId:guid}")]
    public async Task<IActionResult> SessionStatus(Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto>
            {
                Success = true,
                Data = MapSession(session)
            });
        }
        catch (AppException ex)
        {
            return NotFound(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resume([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            await _recoveryService.ResumeAsync(sessionId).ConfigureAwait(false);
            var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto>
            {
                Success = true,
                Message = "Import session resumed.",
                Data = MapSession(session)
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    [HttpGet("Import/Health/{sessionId:guid}")]
    public async Task<IActionResult> Health(Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var session = await _orchestrationService.GetSessionAsync(sessionId, cancellationToken).ConfigureAwait(false);
            var canResume = await _recoveryService.CanResumeAsync(sessionId).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionHealthDto>
            {
                Success = true,
                Data = new ImportSessionHealthDto
                {
                    SessionId = session.SessionId,
                    ImportType = session.ImportType,
                    WorkflowState = session.WorkflowState,
                    TotalRows = session.TotalRows,
                    ValidRows = session.ValidRows,
                    InvalidRows = session.InvalidRows,
                    HasDuplicates = session.HasDuplicates,
                    CanResume = canResume,
                    CurrentOperation = session.ProcessingStartedOn.HasValue ? "Processing" : session.WorkflowState.ToString(),
                    ProcessingNode = session.ProcessingNode,
                    ProcessingStartedOn = session.ProcessingStartedOn,
                    LastUpdatedOn = session.LastUpdatedOn
                }
            });
        }
        catch (AppException ex)
        {
            return NotFound(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Commit([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.CommitAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto>
            {
                Success = true,
                Message = "Import committed successfully.",
                Data = result
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto
            {
                Success = false,
                Message = ex.Message
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Import commit failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to commit staged import rows."
            });
        }
    }

    private static ImportSessionDto MapSession(Business.Imports.Models.ImportSession session)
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

    private static List<ImportReviewRowDto> ApplyReviewFilter(IEnumerable<ImportReviewRowDto> rows, string filter)
    {
        return filter?.ToLowerInvariant() switch
        {
            "invalid" => rows.Where(item => !string.Equals(item.ValidationStatus, "Valid", StringComparison.OrdinalIgnoreCase)).ToList(),
            "duplicate" => rows.Where(item => item.IsDuplicate).ToList(),
            _ => rows.ToList()
        };
    }
}
