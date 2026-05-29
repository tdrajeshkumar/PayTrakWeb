using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Business.Execution.Output.Abstractions;
using PayTrakWeb.Business.Execution.Output.Enums;
using PayTrakWeb.Business.Execution.Output.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("DocumentExecution")]
public sealed class DocumentExecutionController : Controller
{
    private readonly IOperationalContextService _operationalContextService;
    private readonly IDocumentExecutionService _documentExecutionService;
    private readonly ILogger<DocumentExecutionController> _logger;

    public DocumentExecutionController(
        IOperationalContextService operationalContextService,
        IDocumentExecutionService documentExecutionService,
        ILogger<DocumentExecutionController> logger)
    {
        _operationalContextService = operationalContextService;
        _documentExecutionService = documentExecutionService;
        _logger = logger;
    }

    [HttpGet("SamplePreview")]
    public async Task<IActionResult> SamplePreview(int? payGroupId, CancellationToken cancellationToken)
    {
        try
        {
            var request = await BuildSampleRequestAsync(
                OperationalExecutionMode.View,
                DocumentDeliveryKind.Preview,
                DocumentRenderFormat.Html,
                payGroupId,
                cancellationToken).ConfigureAwait(false);

            var result = await _documentExecutionService.ExecuteAsync(request, cancellationToken).ConfigureAwait(false);
            return Content(result.PreviewHtml ?? string.Empty, "text/html");
        }
        catch (AppException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("SampleDownload")]
    public async Task<IActionResult> SampleDownload(int? payGroupId, string format = "pdf", CancellationToken cancellationToken = default)
    {
        try
        {
            var request = await BuildSampleRequestAsync(
                OperationalExecutionMode.Export,
                DocumentDeliveryKind.Download,
                ParseFormat(format),
                payGroupId,
                cancellationToken).ConfigureAwait(false);

            var result = await _documentExecutionService.ExecuteAsync(request, cancellationToken).ConfigureAwait(false);
            return File(result.Content, result.ContentType, result.FileName);
        }
        catch (AppException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("SampleAttachment")]
    public async Task<IActionResult> SampleAttachment(int? payGroupId, CancellationToken cancellationToken)
    {
        try
        {
            var request = await BuildSampleRequestAsync(
                OperationalExecutionMode.Email,
                DocumentDeliveryKind.Attachment,
                DocumentRenderFormat.Pdf,
                payGroupId,
                cancellationToken).ConfigureAwait(false);

            var result = await _documentExecutionService.ExecuteAsync(request, cancellationToken).ConfigureAwait(false);
            return Json(new
            {
                success = true,
                fileName = result.FileName,
                contentType = result.ContentType,
                contentLength = result.Content.Length,
                contentBase64 = Convert.ToBase64String(result.Content)
            });
        }
        catch (AppException ex)
        {
            return BadRequest(new { success = false, message = ex.Message });
        }
    }

    [HttpGet("SamplePackage")]
    public async Task<IActionResult> SamplePackage(int? payGroupId, CancellationToken cancellationToken)
    {
        try
        {
            var pdfRequest = await BuildSampleRequestAsync(
                OperationalExecutionMode.Generate,
                DocumentDeliveryKind.Download,
                DocumentRenderFormat.Pdf,
                payGroupId,
                cancellationToken).ConfigureAwait(false);
            var excelRequest = await BuildSampleRequestAsync(
                OperationalExecutionMode.Export,
                DocumentDeliveryKind.Download,
                DocumentRenderFormat.Excel,
                payGroupId,
                cancellationToken).ConfigureAwait(false);

            var pdfResult = await _documentExecutionService.ExecuteAsync(pdfRequest, cancellationToken).ConfigureAwait(false);
            var excelResult = await _documentExecutionService.ExecuteAsync(excelRequest, cancellationToken).ConfigureAwait(false);
            var package = await _documentExecutionService.CreatePackageAsync(new DocumentPackageRequest
            {
                PackageFileName = "document-execution-sample.zip",
                Items = [pdfResult, excelResult]
            }, cancellationToken).ConfigureAwait(false);

            return File(package.Content, package.ContentType, package.FileName);
        }
        catch (AppException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Document execution package sample failed.");
            return StatusCode(500, "Unable to create sample package.");
        }
    }

    private async Task<DocumentExecutionRequest> BuildSampleRequestAsync(
        OperationalExecutionMode executionMode,
        DocumentDeliveryKind deliveryKind,
        DocumentRenderFormat renderFormat,
        int? payGroupId,
        CancellationToken cancellationToken)
    {
        var resolved = await _operationalContextService.ResolveAsync(new OperationalContextRequest
        {
            WorkspaceName = "DocumentExecution",
            PayGroupId = payGroupId,
            ExecutionMode = executionMode,
            SelectionMode = "Selection",
            EmployeeCodes = ["EMP001", "EMP014", "EMP155"],
            ActiveState = "Active",
            FilterCriteria = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase)
            {
                ["Source"] = "Phase6",
                ["Sample"] = true
            },
            OwnerId = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown"
        }, cancellationToken).ConfigureAwait(false);

        return new DocumentExecutionRequest
        {
            Context = resolved.Context,
            Definition = resolved.Definition,
            Title = "Document Execution Sample",
            BaseFileName = $"document-execution-{executionMode.ToString().ToLowerInvariant()}",
            DeliveryKind = deliveryKind,
            RenderFormat = renderFormat,
            Columns =
            [
                new DocumentExecutionColumn { Key = "EmployeeCode", HeaderText = "Employee Code", DisplayOrder = 1 },
                new DocumentExecutionColumn { Key = "EmployeeName", HeaderText = "Employee Name", DisplayOrder = 2 },
                new DocumentExecutionColumn { Key = "Component", HeaderText = "Component", DisplayOrder = 3 },
                new DocumentExecutionColumn { Key = "Amount", HeaderText = "Amount", DisplayOrder = 4 }
            ],
            Rows =
            [
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["EmployeeCode"] = "EMP001",
                    ["EmployeeName"] = "Anita Rao",
                    ["Component"] = "Basic",
                    ["Amount"] = "45000.00"
                },
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["EmployeeCode"] = "EMP014",
                    ["EmployeeName"] = "Rahul Iyer",
                    ["Component"] = "HRA",
                    ["Amount"] = "22000.00"
                },
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["EmployeeCode"] = "EMP155",
                    ["EmployeeName"] = "Meera Nair",
                    ["Component"] = "Special Allowance",
                    ["Amount"] = "18000.00"
                }
            ],
            Metadata = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Renderer"] = resolved.Definition.Renderer,
                ["DistributionStrategy"] = resolved.Definition.DistributionStrategy,
                ["ExportStrategy"] = resolved.Definition.ExportStrategy
            }
        };
    }

    private static DocumentRenderFormat ParseFormat(string format)
    {
        return format.ToLowerInvariant() switch
        {
            "pdf" => DocumentRenderFormat.Pdf,
            "excel" or "xlsx" => DocumentRenderFormat.Excel,
            "html" => DocumentRenderFormat.Html,
            _ => throw new AppException("Use a supported format: pdf, excel, or html.")
        };
    }
}
