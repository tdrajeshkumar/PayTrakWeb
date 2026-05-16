using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.Models;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
public sealed class ProcessingController : Controller
{
    public IActionResult Process() => View("Placeholder", BuildModel("Processing", "Process"));
    public IActionResult ConfirmProcess() => View("Placeholder", BuildModel("Processing", "Confirm Process"));
    public IActionResult RevokeProcess() => View("Placeholder", BuildModel("Processing", "Revoke Process"));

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
