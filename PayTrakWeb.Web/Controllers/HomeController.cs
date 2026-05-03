using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Web.Models;

namespace PayTrakWeb.Web.Controllers;

public class HomeController : Controller
{
    private readonly IEmployeeService _employeeService;

    public HomeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var employees = await _employeeService.GetEmployeesAsync(cancellationToken);
        var model = new HomeDashboardViewModel
        {
            EmployeeCount = employees.Count,
            ActiveCount = employees.Count(employee => employee.Status.Equals("Active", StringComparison.OrdinalIgnoreCase)),
            Employees = employees.Take(3).ToList()
        };

        return View(model);
    }

    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = HttpContext.TraceIdentifier,
            Message = HttpContext.Items["ErrorMessage"] as string ?? "An unexpected error occurred."
        });
    }
}
