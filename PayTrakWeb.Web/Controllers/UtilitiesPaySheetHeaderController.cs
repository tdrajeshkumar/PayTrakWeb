using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Utilities;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("Utilities/PaySheetHeaderSetting")]
public sealed class UtilitiesPaySheetHeaderController : Controller
{
    private const string StatusTempDataKey = "UtilitiesPaySheetHeaderStatus";
    private const string ErrorTempDataKey = "UtilitiesPaySheetHeaderError";

    private readonly IPaySheetHeaderSettingWorkspaceService _workspaceService;
    private readonly ILogger<UtilitiesPaySheetHeaderController> _logger;

    public UtilitiesPaySheetHeaderController(
        IPaySheetHeaderSettingWorkspaceService workspaceService,
        ILogger<UtilitiesPaySheetHeaderController> logger)
    {
        _workspaceService = workspaceService;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int payGroupId = 0)
    {
        var workspace = await _workspaceService.BuildAsync(payGroupId).ConfigureAwait(false);
        var model = new PaySheetHeaderSettingWorkspaceViewModel
        {
            PayGroupId = payGroupId,
            PayGroups = workspace.PayGroups.Select(item => new SelectListItem
            {
                Value = item.Id.ToString(),
                Text = string.IsNullOrWhiteSpace(item.ShortName) ? item.Name : item.ShortName
            }).ToList(),
            AvailableColumns = workspace.AvailableColumns.Select(item => new PaySheetHeaderColumnViewModel
            {
                ActualColumn = item.ActualColumn,
                DisplayColumn = item.DisplayColumn
            }).ToList(),
            SelectedColumns = workspace.SelectedColumns.Select(item => new PaySheetHeaderSelectionViewModel
            {
                ActualColumn = item.ActualColumn,
                DisplayColumn = item.DisplayColumn,
                SequenceNo = item.SequenceNo,
                IsRequired = item.IsRequired
            }).ToList(),
            StatusMessage = TempData[StatusTempDataKey]?.ToString(),
            ErrorMessage = TempData[ErrorTempDataKey]?.ToString()
        };

        ViewData["NavigationSection"] = "Utilities";
        ViewData["Title"] = model.Title;
        return View("~/Views/Utilities/PaySheetHeaderSetting.cshtml", model);
    }

    [HttpPost("Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(int payGroupId, List<PaySheetHeaderSelectionInputModel>? selections)
    {
        try
        {
            var ownerId = HttpContext.Session.GetString(SessionKeys.Username) ?? "-";
            var result = await _workspaceService.SaveAsync(
                payGroupId,
                (selections ?? []).Select(item => new PaySheetHeaderSelectionDto
                {
                    ActualColumn = item.ActualColumn ?? string.Empty,
                    DisplayColumn = item.DisplayColumn ?? string.Empty,
                    SequenceNo = item.SequenceNo,
                    IsRequired = item.IsRequired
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
            _logger.LogError(ex, "Unable to save pay sheet header settings for pay group {PayGroupId}", payGroupId);
            TempData[ErrorTempDataKey] = "Unable to save pay sheet header settings.";
        }

        return RedirectToAction(nameof(Index), new { payGroupId });
    }
}

public sealed class PaySheetHeaderSelectionInputModel
{
    public string? ActualColumn { get; set; }

    public string? DisplayColumn { get; set; }

    public int SequenceNo { get; set; }

    public bool IsRequired { get; set; }
}
