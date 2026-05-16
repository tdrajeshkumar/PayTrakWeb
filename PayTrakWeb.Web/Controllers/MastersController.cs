using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.Models;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
public sealed class MastersController : Controller
{
    public IActionResult SalaryDetails() => RedirectToAction("FixedEarning", "SalaryDetail");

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
