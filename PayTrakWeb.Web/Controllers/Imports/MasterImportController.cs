using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.MasterImports.Abstractions;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Imports.MasterImports;

namespace PayTrakWeb.Web.Controllers.Imports;

[RequireLogin]
[Route("Imports/MasterImport")]
public sealed class MasterImportController : Controller
{
    private static readonly IReadOnlyList<MasterImportOptionViewModel> MasterOptions =
    [
        CreateOption("BANK", "Bank"),
        CreateOption("CATEGORY", "Category"),
        CreateOption("COSTCENTRE", "Cost Centre"),
        CreateOption("DEPARTMENT", "Department"),
        CreateOption("DESIGNATION", "Designation"),
        CreateOption("DIVISION", "Division"),
        CreateOption("GRADE", "Grade"),
        CreateOption("TDS LOCATION", "TDS Location"),
        CreateOption("LEVEL", "Level"),
        CreateOption("LOCATION", "Location"),
        CreateOption("PAYMODE", "Pay Mode"),
        CreateOption("PROCESS STATUS", "Process Status")
    ];

    private readonly IMasterImportWorkflowService _workflowService;
    private readonly ILogger<MasterImportController> _logger;

    public MasterImportController(IMasterImportWorkflowService workflowService, ILogger<MasterImportController> logger)
    {
        _workflowService = workflowService;
        _logger = logger;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        var model = new MasterImportWorkspaceViewModel
        {
            Title = "Master Import",
            Section = "Import",
            Masters = MasterOptions.ToList()
        };

        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpPost("CreateSession")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSession([FromBody] MasterImportCreateSessionRequestViewModel request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.CreateSessionAsync(
                request.MasterName,
                HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown",
                cancellationToken).ConfigureAwait(false);

            return Json(new OperationResultDto<MasterImportSessionViewModel>
            {
                Success = true,
                Message = "Master import session created.",
                Data = MapSession(result)
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Master import session creation failed.");
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to create master import session." });
        }
    }

    [HttpPost("Upload")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Upload(Guid sessionId, IFormFile file, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.UploadAsync(sessionId, file, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<MasterImportSessionViewModel>
            {
                Success = true,
                Message = "Workbook uploaded successfully.",
                Data = MapSession(result)
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Master import upload failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to upload the master import workbook." });
        }
    }

    [HttpPost("ImportDump")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ImportDump([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var review = await _workflowService.ImportDumpAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<object>
            {
                Success = true,
                Message = "Import dump completed.",
                Data = new
                {
                    sessionId = review.Session.SessionId,
                    totalRows = review.Summary.TotalRows,
                    validRows = review.Summary.ValidRows,
                    errorRows = review.Summary.ErrorRows,
                    workflowState = review.Session.WorkflowState.ToString()
                }
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Master import dump failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to import dump rows." });
        }
    }

    [HttpGet("Review/{sessionId:guid}")]
    public async Task<IActionResult> Review(Guid sessionId, CancellationToken cancellationToken = default)
    {
        var review = await _workflowService.GetReviewAsync(sessionId, cancellationToken).ConfigureAwait(false);
        var model = new MasterImportReviewPageViewModel
        {
            Title = "Master Import Review",
            Section = "Import",
            SessionId = review.Session.SessionId,
            MasterName = review.Context.MasterName,
            DisplayName = review.Context.DisplayName,
            SheetName = review.Context.SheetName,
            WorkflowName = review.Context.WorkflowName,
            TargetTableName = review.Context.TargetTableName,
            Session = MapSession(review.Session),
            Summary = new MasterImportSummaryViewModel
            {
                TotalRows = review.Summary.TotalRows,
                ValidRows = review.Summary.ValidRows,
                ErrorRows = review.Summary.ErrorRows,
                SkippedRows = review.Summary.SkippedRows,
                InsertedRows = review.Summary.InsertedRows,
                Duration = review.Summary.Duration.ToString(@"hh\:mm\:ss")
            },
            ErrorRows = review.Rows
                .Where(item => !item.IsValid)
                .Select(item => new MasterImportReviewRowViewModel
                {
                    RowNumber = item.RowNumber,
                    ShortName = item.ShortName,
                    Name = item.Name,
                    IsValid = item.IsValid,
                    IsCommitted = item.IsCommitted,
                    ValidationSummary = string.Join("<br/>", item.ValidationErrors)
                })
                .ToList(),
            ActivityLog = review.ActivityLog
                .Select(item => new MasterImportActivityLogViewModel
                {
                    ActionOn = item.ActionOn,
                    ActionName = item.ActionName,
                    Details = item.Details ?? string.Empty
                })
                .ToList()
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
            var review = await _workflowService.CommitAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<object>
            {
                Success = true,
                Message = "Master import committed successfully.",
                Data = new
                {
                    sessionId = review.Session.SessionId,
                    insertedRows = review.Summary.InsertedRows,
                    skippedRows = review.Summary.SkippedRows,
                    workflowState = review.Session.WorkflowState.ToString()
                }
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Master import commit failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to import master rows." });
        }
    }

    [HttpGet("DownloadLog/{sessionId:guid}")]
    public async Task<IActionResult> DownloadLog(Guid sessionId, CancellationToken cancellationToken)
    {
        var result = await _workflowService.DownloadLogAsync(sessionId, cancellationToken).ConfigureAwait(false);
        return File(result.Content, result.ContentType, result.FileName);
    }

    private static MasterImportSessionViewModel MapSession(ImportSessionDto session)
    {
        return new MasterImportSessionViewModel
        {
            SessionId = session.SessionId,
            FileName = session.FileName,
            WorkflowState = session.WorkflowState,
            TotalRows = session.TotalRows,
            ValidRows = session.ValidRows,
            InvalidRows = session.InvalidRows,
            HasDuplicates = session.HasDuplicates
        };
    }

    private static MasterImportSessionViewModel MapSession(PayTrakWeb.Business.Imports.Models.ImportSession session)
    {
        return new MasterImportSessionViewModel
        {
            SessionId = session.SessionId,
            FileName = session.FileName,
            WorkflowState = session.WorkflowState,
            TotalRows = session.TotalRows,
            ValidRows = session.ValidRows,
            InvalidRows = session.InvalidRows,
            HasDuplicates = session.HasDuplicates
        };
    }

    private static MasterImportOptionViewModel CreateOption(string masterName, string displayName)
    {
        return new MasterImportOptionViewModel
        {
            MasterName = masterName,
            DisplayName = displayName
        };
    }
}
