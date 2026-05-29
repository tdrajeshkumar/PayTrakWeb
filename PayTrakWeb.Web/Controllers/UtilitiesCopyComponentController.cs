using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Utilities;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("Utilities/CopyComponent")]
public sealed class UtilitiesCopyComponentController : Controller
{
    private const string StatusTempDataKey = "UtilitiesCopyComponentStatus";
    private const string ErrorTempDataKey = "UtilitiesCopyComponentError";

    private readonly ICopyComponentWorkspaceService _workspaceService;
    private readonly ILogger<UtilitiesCopyComponentController> _logger;

    public UtilitiesCopyComponentController(
        ICopyComponentWorkspaceService workspaceService,
        ILogger<UtilitiesCopyComponentController> logger)
    {
        _workspaceService = workspaceService;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int sourcePayGroupId = 0, int targetPayGroupId = 0)
    {
        var workspace = await _workspaceService.BuildAsync(sourcePayGroupId, targetPayGroupId).ConfigureAwait(false);
        var model = new CopyComponentWorkspaceViewModel
        {
            SourcePayGroupId = sourcePayGroupId,
            TargetPayGroupId = targetPayGroupId,
            PayGroups = workspace.PayGroups
                .Select(item => new SelectListItem
                {
                    Value = item.Id.ToString(),
                    Text = string.IsNullOrWhiteSpace(item.ShortName) ? item.Name : item.ShortName
                })
                .ToList(),
            SourceComponents = workspace.SourceComponents
                .Select(item => new CopyComponentListItemViewModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    ShortName = item.ShortName
                })
                .ToList(),
            SelectedComponentIds = workspace.SelectedComponentIds,
            TargetOnlyComponents = workspace.TargetOnlyComponents
                .Select(item => new CopyComponentListItemViewModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    ShortName = item.ShortName
                })
                .ToList(),
            StatusMessage = TempData[StatusTempDataKey]?.ToString(),
            ErrorMessage = TempData[ErrorTempDataKey]?.ToString()
        };

        ViewData["NavigationSection"] = "Utilities";
        ViewData["Title"] = model.Title;
        return View("~/Views/Utilities/CopyComponent.cshtml", model);
    }

    [HttpPost("Save")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(int sourcePayGroupId, int targetPayGroupId, int[]? selectedComponentIds)
    {
        try
        {
            var result = await _workspaceService
                .SaveAsync(sourcePayGroupId, targetPayGroupId, selectedComponentIds ?? [])
                .ConfigureAwait(false);
            TempData[StatusTempDataKey] = result.Message;
        }
        catch (AppException ex)
        {
            TempData[ErrorTempDataKey] = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unable to save copied components from pay group {SourcePayGroupId} to pay group {TargetPayGroupId}", sourcePayGroupId, targetPayGroupId);
            TempData[ErrorTempDataKey] = "Unable to save copied components.";
        }

        return RedirectToAction(nameof(Index), new { sourcePayGroupId, targetPayGroupId });
    }
}
