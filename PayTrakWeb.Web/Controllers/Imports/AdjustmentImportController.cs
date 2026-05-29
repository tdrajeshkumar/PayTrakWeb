using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Imports;
using PayTrakWeb.Business.Imports.AdjustmentImports.Abstractions;
using PayTrakWeb.Business.Imports.AdjustmentImports.Dtos;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Imports.AdjustmentImports;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers.Imports;

[RequireLogin]
[Route("Imports/AdjustmentImport")]
public sealed class AdjustmentImportController : Controller
{
    private readonly IAdjustmentImportWorkflowService _workflowService;
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<AdjustmentImportController> _logger;

    public AdjustmentImportController(
        IAdjustmentImportWorkflowService workflowService,
        IPayGroupService payGroupService,
        ILogger<AdjustmentImportController> logger)
    {
        _workflowService = workflowService;
        _payGroupService = payGroupService;
        _logger = logger;
    }

    [HttpGet("{importType?}")]
    public async Task<IActionResult> Index(string? importType, CancellationToken cancellationToken)
    {
        var resolvedImportType = ResolveImportType(importType);
        var payGroups = await _payGroupService.GetAllAsync().ConfigureAwait(false);
        var model = new AdjustmentImportWorkspaceViewModel
        {
            Title = ResolveTitle(resolvedImportType),
            Section = "Import",
            DefaultImportType = resolvedImportType,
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

    [HttpPost("CreateSession")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSession([FromBody] AdjustmentImportCreateSessionRequestViewModel request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.CreateSessionAsync(new CreateImportSessionRequestDto
            {
                ImportType = ResolveImportType(request.ImportType),
                PayGroupId = request.PayGroupId,
                WageDateFrom = request.WageDateFrom,
                WageDateTo = request.WageDateTo,
                UploadedBy = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown"
            }, cancellationToken).ConfigureAwait(false);

            return Json(new OperationResultDto<AdjustmentImportSessionViewModel>
            {
                Success = true,
                Message = "Adjustment import session created.",
                Data = MapSession(result)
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
            _logger.LogError(ex, "Adjustment import session creation failed.");
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to create adjustment import session."
            });
        }
    }

    [HttpPost("Upload")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(Guid sessionId, IFormFile file, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.UploadAsync(sessionId, file, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<AdjustmentImportSessionViewModel>
            {
                Success = true,
                Message = "Workbook uploaded successfully.",
                Data = MapSession(result)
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
            _logger.LogError(ex, "Adjustment import upload failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to upload the adjustment workbook."
            });
        }
    }

    [HttpPost("Validate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Validate([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.ValidateAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportValidationResponseDto>
            {
                Success = true,
                Message = "Adjustment import validation completed.",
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
            _logger.LogError(ex, "Adjustment import validation failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to validate the adjustment workbook."
            });
        }
    }

    [HttpGet("Review/{sessionId:guid}")]
    public async Task<IActionResult> Review(
        Guid sessionId,
        int pageNumber = 1,
        int pageSize = 100,
        bool? isValid = null,
        bool? conflictRowsOnly = null,
        string? employeeCode = null,
        string? componentCode = null,
        string? validationErrorContains = null,
        string? sortBy = null,
        bool sortDescending = false,
        CancellationToken cancellationToken = default)
    {
        var review = await _workflowService.ReviewAsync(new AdjustmentImportReviewRequest
        {
            SessionId = sessionId,
            PageNumber = pageNumber,
            PageSize = pageSize,
            IsValid = isValid,
            ConflictRowsOnly = conflictRowsOnly,
            EmployeeCode = employeeCode,
            ComponentCode = componentCode,
            ValidationErrorContains = validationErrorContains,
            SortBy = sortBy,
            SortDescending = sortDescending
        }, cancellationToken).ConfigureAwait(false);

        var model = new AdjustmentImportReviewPageViewModel
        {
            Title = "Adjustment Import Review",
            Section = "Import",
            Session = new AdjustmentImportSessionViewModel
            {
                SessionId = sessionId
            },
            Filters = new AdjustmentImportReviewFilterViewModel
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                IsValid = isValid,
                ConflictRowsOnly = conflictRowsOnly,
                EmployeeCode = employeeCode,
                ComponentCode = componentCode,
                ValidationErrorContains = validationErrorContains,
                SortBy = sortBy,
                SortDescending = sortDescending
            },
            Rows = review.Rows.Select(MapReviewRow).ToList(),
            TotalRows = review.TotalRows,
            PageNumber = review.PageNumber,
            PageSize = review.PageSize,
            TotalPages = review.TotalPages,
            InvalidRowsOnPage = review.Rows.Count(row => !row.IsValid),
            ConflictRowsOnPage = review.Rows.Count(row => row.HasConflict)
        };

        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpPost("Commit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Commit([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.CommitAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<AdjustmentImportSessionViewModel>
            {
                Success = true,
                Message = "Adjustment import committed successfully.",
                Data = MapSession(result)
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
            _logger.LogError(ex, "Adjustment import commit failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to commit staged adjustment rows."
            });
        }
    }

    [HttpPost("Resume")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resume([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.ResumeAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<AdjustmentImportSessionViewModel>
            {
                Success = true,
                Message = "Adjustment import session resumed.",
                Data = MapSession(result)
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
            _logger.LogError(ex, "Adjustment import resume failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto
            {
                Success = false,
                Message = "Unable to resume adjustment import session."
            });
        }
    }

    private static string ResolveImportType(string? importType)
    {
        return importType?.Trim().ToLowerInvariant() switch
        {
            "adjustmentdeduction" or "deduction" or "deductions" => ImportTypes.AdjustmentDeduction,
            "adjustmentothers" or "other" or "others" => ImportTypes.AdjustmentOthers,
            _ => ImportTypes.AdjustmentEarning
        };
    }

    private static string ResolveTitle(string importType)
    {
        return importType switch
        {
            var value when string.Equals(value, ImportTypes.AdjustmentDeduction, StringComparison.OrdinalIgnoreCase) => "Adjustment Deductions Import",
            var value when string.Equals(value, ImportTypes.AdjustmentOthers, StringComparison.OrdinalIgnoreCase) => "Adjustment Others Import",
            _ => "Adjustment Earnings Import"
        };
    }

    private static AdjustmentImportSessionViewModel MapSession(ImportSessionDto session)
    {
        return new AdjustmentImportSessionViewModel
        {
            SessionId = session.SessionId,
            ImportType = session.ImportType,
            FileName = session.FileName,
            WorkflowState = session.WorkflowState,
            TotalRows = session.TotalRows,
            ValidRows = session.ValidRows,
            InvalidRows = session.InvalidRows,
            HasDuplicates = session.HasDuplicates,
            PayGroupId = session.PayGroupId,
            WageDateFrom = session.WageDateFrom,
            WageDateTo = session.WageDateTo
        };
    }

    private static AdjustmentImportReviewRowViewModel MapReviewRow(AdjustmentImportReviewRowDto row)
    {
        return new AdjustmentImportReviewRowViewModel
        {
            RowNumber = row.RowNumber,
            EmployeeCode = row.EmployeeCode,
            EmployeeName = row.EmployeeName,
            ComponentCode = row.ComponentCode,
            Amount = row.Amount,
            IsValid = row.IsValid,
            ValidationErrors = row.ValidationErrors,
            HasConflict = row.HasConflict,
            ConflictReason = row.ConflictReason
        };
    }
}
