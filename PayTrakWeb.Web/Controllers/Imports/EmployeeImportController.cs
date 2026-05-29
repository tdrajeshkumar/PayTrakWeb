using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Imports;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.EmployeeImports.Abstractions;
using PayTrakWeb.Business.Imports.EmployeeImports.Dtos;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Imports;

namespace PayTrakWeb.Web.Controllers.Imports;

[RequireLogin]
[Route("Imports/EmployeeImport")]
public sealed class EmployeeImportController : Controller
{
    private readonly IEmployeeImportWorkflowService _workflowService;
    private readonly ILogger<EmployeeImportController> _logger;

    public EmployeeImportController(IEmployeeImportWorkflowService workflowService, ILogger<EmployeeImportController> logger)
    {
        _workflowService = workflowService;
        _logger = logger;
    }

    [HttpGet("{importType?}")]
    public IActionResult Index(string? importType)
    {
        var resolvedImportType = ResolveImportType(importType);
        var model = new SimpleImportWorkspaceViewModel
        {
            Title = ResolveTitle(resolvedImportType),
            Section = "Import",
            Subtitle = "Choose the workbook and upload. Session creation, validation, and staging are handled internally before review opens.",
            ImportType = resolvedImportType,
            RequiresPayGroup = false,
            RequiresPeriod = false
        };

        ViewData["NavigationSection"] = "Import";
        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSession([FromBody] CreateImportSessionRequestViewModel request, CancellationToken cancellationToken)
    {
        try
        {
            var importType = string.IsNullOrWhiteSpace(request.ImportType) ? ImportTypes.NewJoinee : request.ImportType;
            var result = await _workflowService.CreateSessionAsync(new CreateImportSessionRequestDto
            {
                ImportType = importType,
                UploadedBy = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown"
            }, cancellationToken).ConfigureAwait(false);

            return Json(new OperationResultDto<ImportSessionDto> { Success = true, Message = "Employee import session created.", Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee import session creation failed.");
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to create employee import session." });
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
            _logger.LogError(ex, "Employee import upload failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to upload employee workbook." });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Validate([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.ValidateAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportValidationResponseDto> { Success = true, Message = "Employee import validation completed.", Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee import validation failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to validate employee workbook." });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Stage([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.StageAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto> { Success = true, Message = "Employee import rows staged successfully.", Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee import staging failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to stage employee import rows." });
        }
    }

    [HttpGet("Review/{sessionId:guid}")]
    public async Task<IActionResult> Review(Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.GetReviewAsync(sessionId, cancellationToken).ConfigureAwait(false);
            var model = BuildReviewPageModel(result.Session, result.Rows);
            ViewData["NavigationSection"] = "Import";
            ViewData["Title"] = model.Title;
            return View(model);
        }
        catch (AppException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Commit([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.CommitAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto> { Success = true, Message = "Employee import committed successfully.", Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee import commit failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to commit employee import rows." });
        }
    }

    private static string ResolveImportType(string? importType)
    {
        return importType?.Trim().ToLowerInvariant() switch
        {
            "existingemployee" or "existing" => ImportTypes.ExistingEmployee,
            "employeeotherinformation" or "otherinformation" or "other-info" => ImportTypes.EmployeeOtherInformation,
            _ => ImportTypes.NewJoinee
        };
    }

    private static string ResolveTitle(string importType)
    {
        return importType switch
        {
            var value when string.Equals(value, ImportTypes.ExistingEmployee, StringComparison.OrdinalIgnoreCase) => "Existing Employee Import",
            var value when string.Equals(value, ImportTypes.EmployeeOtherInformation, StringComparison.OrdinalIgnoreCase) => "Employees Other Information Import",
            _ => "New Joinee Import"
        };
    }

    private static DynamicImportReviewPageViewModel BuildReviewPageModel(
        PayTrakWeb.Business.Imports.Models.ImportSession session,
        IReadOnlyList<EmployeeImportReviewRowDto> rows)
    {
        var fieldColumns = rows
            .SelectMany(row => row.Fields.Keys)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(key => key, StringComparer.OrdinalIgnoreCase)
            .ToList();

        return new DynamicImportReviewPageViewModel
        {
            Title = ResolveTitle(session.ImportType) + " Review",
            Section = "Import",
            SessionId = session.SessionId,
            ImportType = session.ImportType,
            CommitUrl = "/Imports/EmployeeImport/Commit",
            Rows = rows.Select(row => new DynamicImportReviewRowViewModel
            {
                RowNumber = row.RowNumber,
                EmployeeCode = row.EmployeeCode,
                ValidationStatus = row.ValidationStatus,
                ValidationMessage = row.ValidationMessage,
                IsDuplicate = row.IsDuplicate,
                Fields = row.Fields
            }).ToList(),
            FieldColumns = fieldColumns
        };
    }
}
