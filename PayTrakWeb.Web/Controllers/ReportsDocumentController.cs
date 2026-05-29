using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Abstractions;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Execution.Operational.Models;
using PayTrakWeb.Business.Execution.Output.Abstractions;
using PayTrakWeb.Business.Execution.Output.Enums;
using PayTrakWeb.Business.Execution.Output.Models;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Reports;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("Reports")]
public sealed class ReportsDocumentController : Controller
{
    private readonly IOperationalContextService _operationalContextService;
    private readonly IDocumentExecutionService _documentExecutionService;
    private readonly IPayGroupService _payGroupService;
    private readonly ILogger<ReportsDocumentController> _logger;

    public ReportsDocumentController(
        IOperationalContextService operationalContextService,
        IDocumentExecutionService documentExecutionService,
        IPayGroupService payGroupService,
        ILogger<ReportsDocumentController> logger)
    {
        _operationalContextService = operationalContextService;
        _documentExecutionService = documentExecutionService;
        _payGroupService = payGroupService;
        _logger = logger;
    }

    [HttpGet("")]
    public Task<IActionResult> Index(int payGroupId, int wageMonth = 0, int wageYear = 0, string? selectionMode = null, string? navigationSection = null, CancellationToken cancellationToken = default)
    {
        return RenderWorkspaceAsync("report-browser", payGroupId, wageMonth, wageYear, selectionMode, navigationSection, cancellationToken);
    }

    [HttpGet("Payslip")]
    public Task<IActionResult> Payslip(int payGroupId, int wageMonth = 0, int wageYear = 0, string? selectionMode = null, string? navigationSection = null, CancellationToken cancellationToken = default)
    {
        return RenderWorkspaceAsync("payslip", payGroupId, wageMonth, wageYear, selectionMode, navigationSection, cancellationToken);
    }

    [HttpGet("Taxsheet")]
    public Task<IActionResult> Taxsheet(int payGroupId, int wageMonth = 0, int wageYear = 0, string? selectionMode = null, string? navigationSection = null, CancellationToken cancellationToken = default)
    {
        return RenderWorkspaceAsync("taxsheet", payGroupId, wageMonth, wageYear, selectionMode, navigationSection, cancellationToken);
    }

    [HttpGet("Form16")]
    public Task<IActionResult> Form16(int payGroupId, int wageMonth = 0, int wageYear = 0, string? selectionMode = null, string? navigationSection = null, CancellationToken cancellationToken = default)
    {
        return RenderWorkspaceAsync("form16", payGroupId, wageMonth, wageYear, selectionMode, navigationSection, cancellationToken);
    }

    [HttpGet("ReportBrowser")]
    public Task<IActionResult> ReportBrowser(int payGroupId, int wageMonth = 0, int wageYear = 0, string? selectionMode = null, string? navigationSection = null, CancellationToken cancellationToken = default)
    {
        return RenderWorkspaceAsync("report-browser", payGroupId, wageMonth, wageYear, selectionMode, navigationSection, cancellationToken);
    }

    [HttpGet("Preview/{workspaceKey}")]
    public async Task<IActionResult> Preview(
        string workspaceKey,
        int payGroupId,
        int wageMonth = 0,
        int wageYear = 0,
        string? selectionMode = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var request = await BuildRequestAsync(
                workspaceKey,
                OperationalExecutionMode.View,
                DocumentDeliveryKind.Preview,
                DocumentRenderFormat.Html,
                payGroupId,
                wageMonth,
                wageYear,
                selectionMode,
                cancellationToken).ConfigureAwait(false);

            var result = await _documentExecutionService.ExecuteAsync(request, cancellationToken).ConfigureAwait(false);
            return Content(result.PreviewHtml ?? string.Empty, "text/html");
        }
        catch (AppException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("Download/{workspaceKey}")]
    public async Task<IActionResult> Download(
        string workspaceKey,
        string format = "pdf",
        int payGroupId = 0,
        int wageMonth = 0,
        int wageYear = 0,
        string? selectionMode = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var request = await BuildRequestAsync(
                workspaceKey,
                OperationalExecutionMode.Export,
                DocumentDeliveryKind.Download,
                ParseFormat(format),
                payGroupId,
                wageMonth,
                wageYear,
                selectionMode,
                cancellationToken).ConfigureAwait(false);

            var result = await _documentExecutionService.ExecuteAsync(request, cancellationToken).ConfigureAwait(false);
            return File(result.Content, result.ContentType, result.FileName);
        }
        catch (AppException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("Package/{workspaceKey}")]
    public async Task<IActionResult> Package(
        string workspaceKey,
        int payGroupId = 0,
        int wageMonth = 0,
        int wageYear = 0,
        string? selectionMode = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var pdfRequest = await BuildRequestAsync(
                workspaceKey,
                OperationalExecutionMode.Generate,
                DocumentDeliveryKind.Download,
                DocumentRenderFormat.Pdf,
                payGroupId,
                wageMonth,
                wageYear,
                selectionMode,
                cancellationToken).ConfigureAwait(false);
            var excelRequest = await BuildRequestAsync(
                workspaceKey,
                OperationalExecutionMode.Export,
                DocumentDeliveryKind.Download,
                DocumentRenderFormat.Excel,
                payGroupId,
                wageMonth,
                wageYear,
                selectionMode,
                cancellationToken).ConfigureAwait(false);

            var pdf = await _documentExecutionService.ExecuteAsync(pdfRequest, cancellationToken).ConfigureAwait(false);
            var excel = await _documentExecutionService.ExecuteAsync(excelRequest, cancellationToken).ConfigureAwait(false);
            var package = await _documentExecutionService.CreatePackageAsync(new DocumentPackageRequest
            {
                PackageFileName = $"{workspaceKey}-output.zip",
                Items = [pdf, excel]
            }, cancellationToken).ConfigureAwait(false);

            return File(package.Content, package.ContentType, package.FileName);
        }
        catch (AppException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Document package generation failed for workspace {WorkspaceKey}", workspaceKey);
            return StatusCode(500, "Unable to create report package.");
        }
    }

    private async Task<IActionResult> RenderWorkspaceAsync(
        string workspaceKey,
        int payGroupId,
        int wageMonth,
        int wageYear,
        string? selectionMode,
        string? navigationSection,
        CancellationToken cancellationToken)
    {
        var resolved = await ResolveContextAsync(
            workspaceKey,
            OperationalExecutionMode.View,
            payGroupId,
            wageMonth,
            wageYear,
            selectionMode,
            cancellationToken).ConfigureAwait(false);

        var effectiveMonth = wageMonth == 0 ? DateTime.Today.Month : wageMonth;
        var effectiveYear = wageYear == 0 ? DateTime.Today.Year : wageYear;
        var title = GetWorkspaceTitle(workspaceKey);
        var section = ResolveNavigationSection(navigationSection);
        var model = new ReportsDocumentWorkspaceViewModel
        {
            Section = section,
            WorkspaceKey = workspaceKey,
            Title = title,
            Description = GetWorkspaceDescription(workspaceKey),
            PayGroupId = payGroupId,
            WageMonth = effectiveMonth,
            WageYear = effectiveYear,
            NavigationSection = section,
            SelectionMode = resolved.Context.EmployeeSelection.SelectionMode,
            PayGroups = await LoadPayGroupsAsync().ConfigureAwait(false),
            Context = new ReportsDocumentContextViewModel
            {
                ExecutionKey = resolved.Definition.ExecutionKey,
                Renderer = resolved.Definition.Renderer,
                DistributionStrategy = resolved.Definition.DistributionStrategy,
                ExportStrategy = resolved.Definition.ExportStrategy,
                SessionScope = resolved.Definition.SessionScope.ToString(),
                ResolvedWageDateFrom = resolved.Context.WagePeriod.FromDate?.ToString("dd-MMM-yyyy") ?? "Not resolved",
                ResolvedWageDateTo = resolved.Context.WagePeriod.ToDate?.ToString("dd-MMM-yyyy") ?? "Not resolved",
                SelectionMode = resolved.Context.EmployeeSelection.SelectionMode
            },
            WorkspaceLinks = BuildWorkspaceLinks(payGroupId, effectiveMonth, effectiveYear, resolved.Context.EmployeeSelection.SelectionMode, section),
            Actions = BuildActions(workspaceKey, payGroupId, effectiveMonth, effectiveYear, resolved.Context.EmployeeSelection.SelectionMode, section)
        };

        ViewData["NavigationSection"] = section;
        ViewData["Title"] = model.Title;
        return View("~/Views/ReportsDocument/Index.cshtml", model);
    }

    private static string ResolveNavigationSection(string? navigationSection)
    {
        if (string.Equals(navigationSection, "Import", StringComparison.OrdinalIgnoreCase))
        {
            return "Import";
        }

        if (string.Equals(navigationSection, "Utilities", StringComparison.OrdinalIgnoreCase))
        {
            return "Utilities";
        }

        return "Reports";
    }

    private async Task<OperationalContextResolutionResult> ResolveContextAsync(
        string workspaceKey,
        OperationalExecutionMode mode,
        int payGroupId,
        int wageMonth,
        int wageYear,
        string? selectionMode,
        CancellationToken cancellationToken)
    {
        return await _operationalContextService.ResolveAsync(new OperationalContextRequest
        {
            WorkspaceName = workspaceKey,
            PayGroupId = payGroupId > 0 ? payGroupId : null,
            MonthCode = NormalizeMonthCode(wageMonth == 0 ? DateTime.Today.Month : wageMonth),
            Year = wageYear == 0 ? DateTime.Today.Year : wageYear,
            SelectionMode = string.IsNullOrWhiteSpace(selectionMode) ? "All" : selectionMode.Trim(),
            ActiveState = "Active",
            ExecutionMode = mode,
            OwnerId = HttpContext.Session.GetString(SessionKeys.Username) ?? "unknown",
            OwnershipKey = $"{workspaceKey}:{payGroupId}:{wageMonth}:{wageYear}:{mode}"
        }, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DocumentExecutionRequest> BuildRequestAsync(
        string workspaceKey,
        OperationalExecutionMode mode,
        DocumentDeliveryKind deliveryKind,
        DocumentRenderFormat format,
        int payGroupId,
        int wageMonth,
        int wageYear,
        string? selectionMode,
        CancellationToken cancellationToken)
    {
        var resolved = await ResolveContextAsync(
            workspaceKey,
            mode,
            payGroupId,
            wageMonth,
            wageYear,
            selectionMode,
            cancellationToken).ConfigureAwait(false);

        return new DocumentExecutionRequest
        {
            Context = resolved.Context,
            Definition = resolved.Definition,
            Title = GetWorkspaceTitle(workspaceKey),
            BaseFileName = $"{workspaceKey}-{(wageYear == 0 ? DateTime.Today.Year : wageYear)}-{(wageMonth == 0 ? DateTime.Today.Month : wageMonth):00}",
            DeliveryKind = deliveryKind,
            RenderFormat = format,
            Columns = BuildColumns(workspaceKey),
            Rows = BuildRows(workspaceKey, wageMonth == 0 ? DateTime.Today.Month : wageMonth, wageYear == 0 ? DateTime.Today.Year : wageYear),
            Metadata = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Workspace"] = workspaceKey,
                ["Renderer"] = resolved.Definition.Renderer,
                ["DistributionStrategy"] = resolved.Definition.DistributionStrategy,
                ["ExportStrategy"] = resolved.Definition.ExportStrategy,
                ["SelectionMode"] = resolved.Context.EmployeeSelection.SelectionMode
            }
        };
    }

    private static IReadOnlyList<DocumentExecutionColumn> BuildColumns(string workspaceKey)
    {
        return workspaceKey switch
        {
            "payslip" =>
            [
                new DocumentExecutionColumn { Key = "EmployeeCode", HeaderText = "Employee Code", DisplayOrder = 1 },
                new DocumentExecutionColumn { Key = "EmployeeName", HeaderText = "Employee Name", DisplayOrder = 2 },
                new DocumentExecutionColumn { Key = "GrossPay", HeaderText = "Gross Pay", DisplayOrder = 3 },
                new DocumentExecutionColumn { Key = "NetPay", HeaderText = "Net Pay", DisplayOrder = 4 }
            ],
            "taxsheet" =>
            [
                new DocumentExecutionColumn { Key = "EmployeeCode", HeaderText = "Employee Code", DisplayOrder = 1 },
                new DocumentExecutionColumn { Key = "EmployeeName", HeaderText = "Employee Name", DisplayOrder = 2 },
                new DocumentExecutionColumn { Key = "TaxableIncome", HeaderText = "Taxable Income", DisplayOrder = 3 },
                new DocumentExecutionColumn { Key = "TdsAmount", HeaderText = "TDS Amount", DisplayOrder = 4 }
            ],
            "form16" =>
            [
                new DocumentExecutionColumn { Key = "EmployeeCode", HeaderText = "Employee Code", DisplayOrder = 1 },
                new DocumentExecutionColumn { Key = "EmployeeName", HeaderText = "Employee Name", DisplayOrder = 2 },
                new DocumentExecutionColumn { Key = "PanNumber", HeaderText = "PAN", DisplayOrder = 3 },
                new DocumentExecutionColumn { Key = "Form16Status", HeaderText = "Status", DisplayOrder = 4 }
            ],
            _ =>
            [
                new DocumentExecutionColumn { Key = "ReportName", HeaderText = "Report Name", DisplayOrder = 1 },
                new DocumentExecutionColumn { Key = "Category", HeaderText = "Category", DisplayOrder = 2 },
                new DocumentExecutionColumn { Key = "PreferredOutput", HeaderText = "Preferred Output", DisplayOrder = 3 },
                new DocumentExecutionColumn { Key = "Status", HeaderText = "Status", DisplayOrder = 4 }
            ]
        };
    }

    private static IReadOnlyList<IReadOnlyDictionary<string, string>> BuildRows(string workspaceKey, int wageMonth, int wageYear)
    {
        return workspaceKey switch
        {
            "payslip" =>
            [
                Row(("EmployeeCode", "EMP001"), ("EmployeeName", "Anita Rao"), ("GrossPay", "78,500.00"), ("NetPay", "64,220.00")),
                Row(("EmployeeCode", "EMP014"), ("EmployeeName", "Rahul Iyer"), ("GrossPay", "66,400.00"), ("NetPay", "54,110.00")),
                Row(("EmployeeCode", "EMP155"), ("EmployeeName", "Meera Nair"), ("GrossPay", "59,750.00"), ("NetPay", "49,005.00"))
            ],
            "taxsheet" =>
            [
                Row(("EmployeeCode", "EMP001"), ("EmployeeName", "Anita Rao"), ("TaxableIncome", "9,85,000.00"), ("TdsAmount", "86,420.00")),
                Row(("EmployeeCode", "EMP014"), ("EmployeeName", "Rahul Iyer"), ("TaxableIncome", "8,10,000.00"), ("TdsAmount", "67,910.00")),
                Row(("EmployeeCode", "EMP155"), ("EmployeeName", "Meera Nair"), ("TaxableIncome", "7,42,500.00"), ("TdsAmount", "58,220.00"))
            ],
            "form16" =>
            [
                Row(("EmployeeCode", "EMP001"), ("EmployeeName", "Anita Rao"), ("PanNumber", "ABCDE1234F"), ("Form16Status", $"Ready FY {wageYear}-{wageYear + 1}")),
                Row(("EmployeeCode", "EMP014"), ("EmployeeName", "Rahul Iyer"), ("PanNumber", "PQRSX5678L"), ("Form16Status", $"Ready FY {wageYear}-{wageYear + 1}")),
                Row(("EmployeeCode", "EMP155"), ("EmployeeName", "Meera Nair"), ("PanNumber", "ZXCVB2468P"), ("Form16Status", $"Pending Signature FY {wageYear}-{wageYear + 1}"))
            ],
            _ =>
            [
                Row(("ReportName", "Payslip"), ("Category", "Employee Reports"), ("PreferredOutput", "PDF"), ("Status", $"Ready {wageMonth:00}/{wageYear}")),
                Row(("ReportName", "Taxsheet"), ("Category", "Tax Reports"), ("PreferredOutput", "PDF / Excel"), ("Status", $"Ready {wageMonth:00}/{wageYear}")),
                Row(("ReportName", "Form16"), ("Category", "Statutory Reports"), ("PreferredOutput", "PDF"), ("Status", $"FY {wageYear}-{wageYear + 1}")),
                Row(("ReportName", "Consolidated Paysheet"), ("Category", "Payroll Reports"), ("PreferredOutput", "Excel"), ("Status", $"Open {wageMonth:00}/{wageYear}"))
            ]
        };
    }

    private IReadOnlyList<ReportsDocumentLinkViewModel> BuildWorkspaceLinks(int payGroupId, int wageMonth, int wageYear, string selectionMode, string navigationSection)
    {
        return
        [
            BuildWorkspaceLink("Payslip", "Generate employee payslip previews and downloads from the shared document execution path.", Url.Action("Payslip", new { payGroupId, wageMonth, wageYear, selectionMode, navigationSection }) ?? "#", "PDF"),
            BuildWorkspaceLink("Taxsheet", "Generate taxsheet previews and exports through the same renderer-backed workflow.", Url.Action("Taxsheet", new { payGroupId, wageMonth, wageYear, selectionMode, navigationSection }) ?? "#", "Tax"),
            BuildWorkspaceLink("Form16", "Keep Form16 generation under Reports while routing execution through the unified output engine.", Url.Action("Form16", new { payGroupId, wageMonth, wageYear, selectionMode, navigationSection }) ?? "#", "FY"),
            BuildWorkspaceLink("Report Browser", "Use one report hub for preview, download, and packaging actions.", Url.Action("ReportBrowser", new { payGroupId, wageMonth, wageYear, selectionMode, navigationSection }) ?? "#", "Hub")
        ];
    }

    private IReadOnlyList<ReportsDocumentActionViewModel> BuildActions(string workspaceKey, int payGroupId, int wageMonth, int wageYear, string selectionMode, string navigationSection)
    {
        return
        [
            BuildAction("HTML Preview", "Open an inline document preview generated by DocumentExecutionService.", Url.Action("Preview", new { workspaceKey, payGroupId, wageMonth, wageYear, selectionMode, navigationSection }) ?? "#", "outline-primary"),
            BuildAction("PDF Download", "Download a PDF artifact for the current report workspace.", Url.Action("Download", new { workspaceKey, format = "pdf", payGroupId, wageMonth, wageYear, selectionMode, navigationSection }) ?? "#", "success"),
            BuildAction("Excel Download", "Download an Excel artifact for the current report workspace.", Url.Action("Download", new { workspaceKey, format = "excel", payGroupId, wageMonth, wageYear, selectionMode, navigationSection }) ?? "#", "outline-success"),
            BuildAction("Package Output", "Create a ZIP package containing multiple rendered artifacts for the same workspace.", Url.Action("Package", new { workspaceKey, payGroupId, wageMonth, wageYear, selectionMode, navigationSection }) ?? "#", "outline-dark")
        ];
    }

    private async Task<IReadOnlyList<TransactionPayGroupOptionViewModel>> LoadPayGroupsAsync()
    {
        var payGroups = await _payGroupService.GetAllAsync().ConfigureAwait(false);
        return payGroups.Select(item => new TransactionPayGroupOptionViewModel
        {
            Id = item.Id,
            Name = item.ShortName,
            ShortName = item.ShortName
        }).ToList();
    }

    private static ReportsDocumentLinkViewModel BuildWorkspaceLink(string title, string description, string href, string badge)
    {
        return new ReportsDocumentLinkViewModel
        {
            Title = title,
            Description = description,
            Href = href,
            Badge = badge
        };
    }

    private static ReportsDocumentActionViewModel BuildAction(string label, string description, string href, string tone)
    {
        return new ReportsDocumentActionViewModel
        {
            Label = label,
            Description = description,
            Href = href,
            Tone = tone
        };
    }

    private static Dictionary<string, string> Row(params (string key, string value)[] cells)
    {
        return cells.ToDictionary(item => item.key, item => item.value, StringComparer.OrdinalIgnoreCase);
    }

    private static string GetWorkspaceTitle(string workspaceKey)
    {
        return workspaceKey switch
        {
            "payslip" => "Payslip",
            "taxsheet" => "Taxsheet",
            "form16" => "Form16",
            _ => "Report Browser"
        };
    }

    private static string GetWorkspaceDescription(string workspaceKey)
    {
        return workspaceKey switch
        {
            "payslip" => "Preserve the familiar Reports -> Payslip entry while generating preview and download outputs through the shared document engine.",
            "taxsheet" => "Keep Taxsheet as analyst-facing vocabulary while consolidating rendering, export, and preview behavior underneath.",
            "form16" => "Form16 stays where payroll analysts expect it, but the execution path now resolves through OperationalContext and DocumentExecutionService.",
            _ => "Report Browser becomes the common operational export workspace for browsing, previewing, downloading, and packaging payroll artifacts."
        };
    }

    private static string? NormalizeMonthCode(int wageMonth)
    {
        if (wageMonth is < 1 or > 12)
        {
            return null;
        }

        return new DateTime(2000, wageMonth, 1).ToString("MMM").ToUpperInvariant();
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
