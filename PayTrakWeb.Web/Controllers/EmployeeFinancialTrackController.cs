using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.ViewModels.EmployeeFinancialTrack;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
[Route("EmployeeFinancialTrack")]
public sealed class EmployeeFinancialTrackController : Controller
{
    [HttpGet("")]
    public IActionResult Index()
    {
        var model = new EmployeeFinancialTrackViewModel
        {
            Cards =
            [
                new EmployeeFinancialTrackCardViewModel
                {
                    Key = "lic",
                    Label = "LIC Details",
                    Summary = "Employee-level LIC policy maintenance is already live as a declaration-style operational workspace. Legacy import behavior exists, but the web implementation is intentionally kept on the shared track until lifecycle and review expectations are aligned.",
                    CurrentState = "Operational workspace is live",
                    ImportState = "Import execution pending",
                    LifecycleState = "Policy maintenance only",
                    PrimaryActionLabel = "Open LIC Workspace",
                    PrimaryActionUrl = Url.Action("Index", "LicDetails"),
                    RelatedLinks =
                    [
                        Link("LIC Workspace", Url.Action("Index", "LicDetails"))
                    ]
                },
                new EmployeeFinancialTrackCardViewModel
                {
                    Key = "lop",
                    Label = "Loss Of Pay",
                    Summary = "LOP currently rides through the leave entry operating model, where pay-group wage-period validation, overlap validation, and audit are already enforced. This is the trusted web surface for create and update behavior today.",
                    CurrentState = "Operational workspace is live",
                    ImportState = "Separate LOP import not implemented",
                    LifecycleState = "Create and update supported",
                    PrimaryActionLabel = "Open Leave / LOP Workspace",
                    PrimaryActionUrl = Url.Action("Index", "LeaveEntry"),
                    RelatedLinks =
                    [
                        Link("Leave / LOP Workspace", Url.Action("Index", "LeaveEntry"))
                    ]
                },
                new EmployeeFinancialTrackCardViewModel
                {
                    Key = "lop-delete",
                    Label = "LOP Delete",
                    Summary = "Legacy exposes a dedicated LOP deletion workflow, and the web layer now provides a controlled review surface for candidate LOP rows. Actual delete persistence remains intentionally blocked until payroll-state lifecycle rules are ported deliberately.",
                    CurrentState = "Lifecycle review workspace is live",
                    ImportState = "Legacy import target registered only",
                    LifecycleState = "Controlled delete review only",
                    PrimaryActionLabel = "Open LOP Delete Review",
                    PrimaryActionUrl = Url.Action("Delete", "LossOfPayLifecycle"),
                    RelatedLinks =
                    [
                        Link("LOP Delete Review", Url.Action("Delete", "LossOfPayLifecycle")),
                        Link("Current Leave / LOP Workspace", Url.Action("Index", "LeaveEntry"))
                    ]
                },
                new EmployeeFinancialTrackCardViewModel
                {
                    Key = "lop-repay",
                    Label = "LOP Repay",
                    Summary = "Legacy also separates LOP repay handling, which suggests stronger payroll-state dependencies than a normal leave edit. The web app now provides a repayment review surface while intentionally avoiding fake persistence until downstream lifecycle rules are implemented safely.",
                    CurrentState = "Lifecycle review workspace is live",
                    ImportState = "Legacy import target registered only",
                    LifecycleState = "Controlled repay review only",
                    PrimaryActionLabel = "Open LOP Repay Review",
                    PrimaryActionUrl = Url.Action("Repay", "LossOfPayLifecycle"),
                    RelatedLinks =
                    [
                        Link("LOP Repay Review", Url.Action("Repay", "LossOfPayLifecycle")),
                        Link("Current Leave / LOP Workspace", Url.Action("Index", "LeaveEntry"))
                    ]
                }
            ]
        };

        ViewData["Title"] = model.Title;
        return View(model);
    }

    private static EmployeeFinancialTrackActionLinkViewModel Link(string label, string? url)
    {
        return new EmployeeFinancialTrackActionLinkViewModel
        {
            Label = label,
            Url = url ?? string.Empty
        };
    }
}
