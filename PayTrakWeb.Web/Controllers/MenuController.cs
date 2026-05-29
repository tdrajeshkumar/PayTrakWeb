using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.Models;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
public sealed class MenuController : Controller
{
    public IActionResult File() => View("Placeholder", BuildModel("File", "File"));
    public IActionResult Import() => RedirectToAction("Index", "Import");
    public IActionResult Utilities() => RedirectToAction("Index", "UtilitiesOperational");
    public IActionResult Invoice() => View("Placeholder", BuildModel("Invoice", "Invoice"));
    public IActionResult Statutory() => View("Placeholder", BuildModel("Statutory", "Statutory"));
    public IActionResult Reports() => RedirectToAction("Index", "ReportsDocument");
    public IActionResult Window() => View("Placeholder", BuildModel("Window", "Window"));

    private static MenuPageViewModel BuildModel(string section, string pageTitle)
    {
        return new MenuPageViewModel
        {
            Section = section,
            PageTitle = pageTitle,
            Description = "This placeholder keeps the menu structure navigable while the actual payroll screen is migrated."
        };
    }
}
