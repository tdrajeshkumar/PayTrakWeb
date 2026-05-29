using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Utilities;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("Utilities/TaxSheetHeaderSetting")]
public sealed class UtilitiesTaxSheetHeaderController : Controller
{
    private const string StatusTempDataKey = "UtilitiesTaxSheetHeaderStatus";
    private const string ErrorTempDataKey = "UtilitiesTaxSheetHeaderError";

    private readonly ITaxSheetHeaderSettingWorkspaceService _workspaceService;
    private readonly ILogger<UtilitiesTaxSheetHeaderController> _logger;

    public UtilitiesTaxSheetHeaderController(
        ITaxSheetHeaderSettingWorkspaceService workspaceService,
        ILogger<UtilitiesTaxSheetHeaderController> logger)
    {
        _workspaceService = workspaceService;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index()
    {
        var model = new TaxSheetHeaderSettingWorkspaceViewModel();

        try
        {
            var workspace = await _workspaceService.BuildAsync().ConfigureAwait(false);
            model = new TaxSheetHeaderSettingWorkspaceViewModel
            {
                WorkspaceVersion = workspace.WorkspaceVersion,
                Rows = workspace.Rows.Select(row => new TaxSheetHeaderSettingRowViewModel
                {
                    TaxColumnName = row.TaxColumnName,
                    ComponentType = row.ComponentType,
                    SequenceOrder = row.SequenceOrder,
                    TaxSheet = row.TaxSheet,
                    OneTimeTax = row.OneTimeTax,
                    Arrear = row.Arrear
                }).ToList()
            };
        }
        catch (AppException ex)
        {
            model.ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to load tax-sheet header settings workspace.");
            model.ErrorMessage = "Unable to load tax-sheet header settings.";
        }

        model.StatusMessage ??= TempData[StatusTempDataKey]?.ToString();
        model.ErrorMessage ??= TempData[ErrorTempDataKey]?.ToString();

        ViewData["NavigationSection"] = "Utilities";
        ViewData["Title"] = model.Title;
        return View("~/Views/Utilities/TaxSheetHeaderSetting.cshtml", model);
    }

    [HttpPost("Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(string? workspaceVersion, List<TaxSheetHeaderSettingRowInputModel>? rows)
    {
        try
        {
            var ownerId = HttpContext.Session.GetString(SessionKeys.Username) ?? "-";
            var result = await _workspaceService.SaveAsync(
                workspaceVersion ?? string.Empty,
                (rows ?? []).Select(item => new TaxSheetHeaderSettingRowDto
                {
                    TaxColumnName = item.TaxColumnName ?? string.Empty,
                    ComponentType = item.ComponentType ?? string.Empty,
                    SequenceOrder = item.SequenceOrder,
                    TaxSheet = item.TaxSheet,
                    OneTimeTax = item.OneTimeTax,
                    Arrear = item.Arrear
                }).ToList(),
                ownerId).ConfigureAwait(false);
            TempData[StatusTempDataKey] = result.Message;
        }
        catch (AppException ex)
        {
            TempData[ErrorTempDataKey] = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to save tax-sheet header settings.");
            TempData[ErrorTempDataKey] = "Unable to save tax-sheet header settings.";
        }

        return RedirectToAction(nameof(Index));
    }
}

public sealed class TaxSheetHeaderSettingRowInputModel
{
    public string? TaxColumnName { get; set; }

    public string? ComponentType { get; set; }

    public decimal SequenceOrder { get; set; }

    public bool TaxSheet { get; set; }

    public bool OneTimeTax { get; set; }

    public bool Arrear { get; set; }
}
