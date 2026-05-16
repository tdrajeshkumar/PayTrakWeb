using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Common.Constants;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.ComponentMaster;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
public sealed class ComponentMasterController : Controller
{
    private readonly IComponentMasterService _service;
    private readonly ILogger<ComponentMasterController> _logger;

    public ComponentMasterController(
        IComponentMasterService service,
        ILogger<ComponentMasterController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await BuildPageModelAsync());
    }

    [HttpGet]
    public async Task<JsonResult> GetAll()
    {
        try
        {
            var data = await _service.GetAllAsync();
            return Json(new
            {
                success = true,
                message = "Records loaded successfully",
                data
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while loading Component Master records");
            return Json(new
            {
                success = false,
                message = "Unexpected error occurred",
                data = Array.Empty<object>()
            });
        }
    }

    [HttpGet]
    public async Task<JsonResult> Search(string search)
    {
        try
        {
            var data = await _service.SearchAsync(search ?? string.Empty);
            return Json(new
            {
                success = true,
                message = "Search completed successfully",
                data
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while searching Component Master");
            return Json(new
            {
                success = false,
                message = "Unexpected error occurred",
                data = Array.Empty<object>()
            });
        }
    }

    [HttpGet]
    public async Task<JsonResult> GetById(int id)
    {
        try
        {
            var data = await _service.GetByIdAsync(id);
            if (data is null)
            {
                return Json(new
                {
                    success = false,
                    message = "Component not found",
                    data = (object?)null
                });
            }

            return Json(new
            {
                success = true,
                message = "Record loaded successfully",
                data
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while loading Component Master {ComponentId}", id);
            return Json(new
            {
                success = false,
                message = "Unexpected error occurred",
                data = (object?)null
            });
        }
    }

    [HttpGet]
    public async Task<JsonResult> GetPayGroups(int componentId = 0)
    {
        try
        {
            var data = await _service.GetPayGroupsAsync(componentId);
            return Json(new
            {
                success = true,
                message = "Pay groups loaded successfully",
                data
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while loading pay groups for Component Master {ComponentId}", componentId);
            return Json(new
            {
                success = false,
                message = "Unexpected error occurred",
                data = Array.Empty<object>()
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] ComponentMasterDto dto)
    {
        try
        {
            var id = await _service.SaveAsync(dto);
            return Json(new
            {
                success = true,
                message = "Saved successfully",
                data = new { id }
            });
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Validation failed while saving Component Master");
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                data = (object?)null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving Component Master");
            return StatusCode(500, new
            {
                success = false,
                message = "Unexpected error occurred",
                data = (object?)null
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update([FromBody] ComponentMasterDto dto)
    {
        try
        {
            await _service.UpdateAsync(dto);
            return Json(new
            {
                success = true,
                message = "Updated successfully",
                data = new { id = dto.Id }
            });
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Validation failed while updating Component Master");
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                data = (object?)null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating Component Master {ComponentId}", dto.Id);
            return StatusCode(500, new
            {
                success = false,
                message = "Unexpected error occurred",
                data = (object?)null
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var deleted = await _service.SoftDeleteAsync(id);
            return Json(new
            {
                success = deleted,
                message = deleted ? "Deleted successfully" : "Delete failed",
                data = new { id }
            });
        }
        catch (AppException ex)
        {
            _logger.LogWarning(ex, "Validation failed while deleting Component Master");
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                data = (object?)null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting Component Master {ComponentId}", id);
            return StatusCode(500, new
            {
                success = false,
                message = "Unexpected error occurred",
                data = (object?)null
            });
        }
    }

    private async Task<ComponentMasterPageViewModel> BuildPageModelAsync()
    {
        return new ComponentMasterPageViewModel
        {
            ComponentTypes = (await _service.GetComponentTypesAsync())
                .Select(MapSelectItem)
                .ToList(),
            DataTypes = (await _service.GetDataTypesAsync())
                .Select(MapSelectItem)
                .ToList(),
            CalculationTypes = (await _service.GetCalculationTypesAsync())
                .Select(MapSelectItem)
                .ToList(),
            RoundOffOptions =
            [
                new SelectListItem { Value = ComponentMasterLookupConstants.RoundOffTo.Lower, Text = "Lower" },
                new SelectListItem { Value = ComponentMasterLookupConstants.RoundOffTo.Higher, Text = "Higher" },
                new SelectListItem { Value = ComponentMasterLookupConstants.RoundOffTo.Nearest, Text = "Nearest" },
                new SelectListItem { Value = ComponentMasterLookupConstants.RoundOffTo.None, Text = "None" }
            ],
            ClientConfig = new ComponentMasterClientConfigViewModel
            {
                FixedCalculationTypeId = ComponentMasterLookupConstants.CalculationType.Fixed,
                FormulaCalculationTypeId = ComponentMasterLookupConstants.CalculationType.Formula,
                VariableCalculationTypeId = ComponentMasterLookupConstants.CalculationType.Variable,
                EarningComponentTypeId = ComponentMasterLookupConstants.ComponentType.Earning,
                DeductionComponentTypeId = ComponentMasterLookupConstants.ComponentType.Deduction,
                OthersComponentTypeId = ComponentMasterLookupConstants.ComponentType.Others,
                NumberDataTypeId = ComponentMasterLookupConstants.DataType.Number,
                BooleanDataTypeId = ComponentMasterLookupConstants.DataType.Boolean,
                StringDataTypeId = ComponentMasterLookupConstants.DataType.String,
                RoundOffLowerCode = ComponentMasterLookupConstants.RoundOffTo.Lower,
                RoundOffHigherCode = ComponentMasterLookupConstants.RoundOffTo.Higher,
                RoundOffNearestCode = ComponentMasterLookupConstants.RoundOffTo.Nearest,
                RoundOffNoneCode = ComponentMasterLookupConstants.RoundOffTo.None
            }
        };
    }

    private static SelectListItem MapSelectItem(LookupItemDto item)
    {
        return new SelectListItem
        {
            Value = item.Id.ToString(),
            Text = item.Name
        };
    }
}
