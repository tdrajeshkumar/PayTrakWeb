using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Business.Imports;
using PayTrakWeb.Business.Imports.Dtos;
using PayTrakWeb.Business.Imports.PairedImports.Abstractions;
using PayTrakWeb.Business.Imports.PairedImports.Dtos;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Imports;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers.Imports;

[RequireLogin]
[Route("Imports/PairedImport")]
public sealed class PairedImportController : Controller
{
    private readonly IPairedImportWorkflowService _workflowService;
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<PairedImportController> _logger;

    public PairedImportController(
        IPairedImportWorkflowService workflowService,
        IPayGroupService payGroupService,
        ILogger<PairedImportController> logger)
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
        var model = new SimpleImportWorkspaceViewModel
        {
            Title = ResolveTitle(resolvedImportType),
            Section = "Import",
            Subtitle = "Choose the workbook and upload. Session creation, validation, and staging are handled internally before review opens.",
            ImportType = resolvedImportType,
            RequiresPayGroup = true,
            RequiresPeriod = true,
            PayGroups = payGroups.Select(item => new TransactionPayGroupOptionViewModel
            {
                Id = item.Id,
                Name = item.ShortName,
                ShortName = item.ShortName
            }).ToList()
        };

        ViewData["NavigationSection"] = "Import";
        ViewData["Title"] = model.Title;
        return View(model);
    }

    [HttpPost("CreateSession")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSession([FromBody] CreateImportSessionRequestViewModel request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.CreateSessionAsync(new CreateImportSessionRequestDto
            {
                ImportType = request.ImportType,
                PayGroupId = request.PayGroupId,
                WageDateFrom = request.WageDateFrom,
                WageDateTo = request.WageDateTo,
                UploadedBy = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown"
            }, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto> { Success = true, Message = "Paired import session created.", Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Paired import session creation failed.");
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to create paired import session." });
        }
    }

    [HttpPost("Upload")]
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
            _logger.LogError(ex, "Paired import upload failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to upload paired import workbook." });
        }
    }

    [HttpPost("Validate")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Validate([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.ValidateAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportValidationResponseDto> { Success = true, Message = "Paired import validation completed.", Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Paired import validation failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to validate paired import workbook." });
        }
    }

    [HttpPost("Stage")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Stage([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.StageAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto> { Success = true, Message = "Paired import rows staged successfully.", Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Paired import staging failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to stage paired import rows." });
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

    [HttpPost("Commit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Commit([FromBody] Guid sessionId, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _workflowService.CommitAsync(sessionId, cancellationToken).ConfigureAwait(false);
            return Json(new OperationResultDto<ImportSessionDto> { Success = true, Message = "Paired import committed successfully.", Data = result });
        }
        catch (AppException ex)
        {
            return BadRequest(new OperationResultDto { Success = false, Message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Paired import commit failed for session {SessionId}", sessionId);
            return StatusCode(500, new OperationResultDto { Success = false, Message = "Unable to commit paired import rows." });
        }
    }

    private static string ResolveImportType(string? importType)
    {
        return importType?.Trim().ToLowerInvariant() switch
        {
            "taxproof" or "tax-proof" => ImportTypes.TaxProof,
            "rentdeclaration" or "rent-declaration" => ImportTypes.RentDeclaration,
            "rentproof" or "rent-proof" => ImportTypes.RentProof,
            _ => ImportTypes.TaxDeclaration
        };
    }

    private static string ResolveTitle(string importType)
    {
        return importType switch
        {
            var value when string.Equals(value, ImportTypes.TaxProof, StringComparison.OrdinalIgnoreCase) => "Tax Proof Import",
            var value when string.Equals(value, ImportTypes.RentDeclaration, StringComparison.OrdinalIgnoreCase) => "Rent Declaration Import",
            var value when string.Equals(value, ImportTypes.RentProof, StringComparison.OrdinalIgnoreCase) => "Rent Proof Import",
            _ => "Tax Declaration Import"
        };
    }

    private static DynamicImportReviewPageViewModel BuildReviewPageModel(
        PayTrakWeb.Business.Imports.Models.ImportSession session,
        IReadOnlyList<PairedImportReviewRowDto> rows)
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
            CommitUrl = "/Imports/PairedImport/Commit",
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
