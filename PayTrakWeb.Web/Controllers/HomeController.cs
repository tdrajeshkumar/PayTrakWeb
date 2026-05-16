using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.Models;

namespace PayTrakWeb.Web.Controllers;

[RequireLogin]
public class HomeController : Controller
{
    public IActionResult Index()
    {
        var model = new HomeDashboardViewModel
        {
            Username = HttpContext.Session.GetString(SessionKeys.Username) ?? "protel"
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
