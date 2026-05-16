using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.Employees;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
public sealed class EmployeesController : Controller
{
    private readonly IEmployeeService _employeeService;
    private readonly ILogger<EmployeesController> _logger;

    public EmployeesController(IEmployeeService employeeService, ILogger<EmployeesController> logger)
    {
        _employeeService = employeeService;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(BuildPageModel());
    }

    [HttpGet]
    public async Task<IActionResult> GetLookups(CancellationToken cancellationToken)
    {
        try
        {
            var lookups = await _employeeService.GetEmployeeMasterLookupsAsync(cancellationToken);
            return Json(new
            {
                success = true,
                message = "Employee lookups loaded successfully",
                data = lookups
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee lookup load failed");
            return StatusCode(500, new
            {
                success = false,
                message = "Unable to load employee lookups",
                data = (object?)null
            });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            var employees = await _employeeService.GetAllAsync(cancellationToken);
            return Json(new
            {
                success = true,
                message = "Employee records loaded successfully",
                data = employees
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee get-all failed");
            return StatusCode(500, new
            {
                success = false,
                message = "Unable to load employee records",
                data = Array.Empty<object>()
            });
        }
    }

    [HttpGet("Employees/Get/{id:int}")]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
    {
        try
        {
            var employee = await _employeeService.GetByIdAsync(id, cancellationToken);
            if (employee is null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Employee not found",
                    data = (object?)null
                });
            }

            return Json(new
            {
                success = true,
                message = "Employee loaded successfully",
                data = employee
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee get failed for {EmployeeId}", id);
            return StatusCode(500, new
            {
                success = false,
                message = "Unable to load employee details",
                data = (object?)null
            });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] EmployeeSaveRequestDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _employeeService.SaveAsync(dto, cancellationToken);
            return Json(new
            {
                success = result.Success,
                message = result.Message,
                data = new
                {
                    id = result.Id
                }
            });
        }
        catch (AppException ex)
        {
            _logger.LogError(ex, "Employee save failed");
            return BadRequest(new
            {
                success = false,
                message = ex.Message,
                data = (object?)null
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Employee save failed");
            return StatusCode(500, new
            {
                success = false,
                message = "Unable to save employee record",
                data = (object?)null
            });
        }
    }

    private static EmployeeViewModel BuildPageModel()
    {
        return new EmployeeViewModel
        {
            GenderOptions =
            [
                new SelectListItem { Value = "M", Text = "Male" },
                new SelectListItem { Value = "F", Text = "Female" }
            ]
        };
    }
}
