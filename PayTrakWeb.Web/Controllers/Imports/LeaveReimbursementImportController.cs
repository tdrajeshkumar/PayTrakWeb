using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Imports;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.LeaveReimbursementImports.Abstractions;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Imports;

namespace PayTrakWeb.Web.Controllers.Imports;

[RequireLogin]
public sealed class LeaveReimbursementImportController : Controller
{
    private readonly ILeaveReimbursementImportWorkflowService _workflowService;
    private readonly ILogger<LeaveReimbursementImportController> _logger;

    public LeaveReimbursementImportController(ILeaveReimbursementImportWorkflowService workflowService, ILogger<LeaveReimbursementImportController> logger)
    {
        _workflowService = workflowService;
        _logger = logger;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSession([FromBody] CreateImportSessionRequestViewModel request, CancellationToken cancellationToken)
    {
        try
        {
            var importType = string.IsNullOrWhiteSpace(request.ImportType) ? ImportTypes.LeaveBalance : request.ImportType;
            var result = await _workflowService.CreateSessionAsync(new CreateImportSessionRequestDto
            {
                ImportType = importType,
                PayGroupId = request.PayGroupId,
                WageDateFrom = request.WageDateFrom,
                WageDateTo = request.WageDateTo,
                UploadedBy = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown"
            }, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto> { Success = true, Message = "Import session created.", Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave/reimbursement import session creation failed.");
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to create import session." });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(Guid sessionId, IFormFile file, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.UploadAsync(sessionId, file, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto> { Success = true, Message = "Workbook uploaded successfully.", Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave/reimbursement import upload failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to upload workbook." });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Validate([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.ValidateAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportValidationResponseDto> { Success = true, Message = "Validation completed.", Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave/reimbursement import validation failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to validate workbook." });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Stage([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.StageAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto> { Success = true, Message = "Rows staged successfully.", Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave/reimbursement import staging failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to stage import rows." });
        }
    }

    [HttpGet]
    public async Task<IActionResult> Review(Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.GetReviewAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<object> { Success = true, Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Commit([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.CommitAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto> { Success = true, Message = "Import committed successfully.", Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Leave/reimbursement import commit failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to commit import rows." });
        }
    }
}
