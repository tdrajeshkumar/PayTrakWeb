using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;

namespace PayTrakWeb.Web.Controllers;

public sealed class EmployeesController : Controller
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var employees = await _employeeService.GetEmployeesAsync(cancellationToken);
        return View(employees);
    }
}
