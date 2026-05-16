using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.Models;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
public sealed class TransactionsController : Controller
{
    public IActionResult VariableEarnings() => View("Placeholder", BuildModel("Transactions", "Variable Earnings"));
    public IActionResult VariableDeduction() => View("Placeholder", BuildModel("Transactions", "Variable Deduction"));
    public IActionResult VariableOthers() => View("Placeholder", BuildModel("Transactions", "Variable Others"));
    public IActionResult AdjustmentEntry() => View("Placeholder", BuildModel("Transactions", "Adjustment Entry"));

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
