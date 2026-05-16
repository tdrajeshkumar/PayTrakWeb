using Microsoft.AspNetCore.Mvc;
using PayTrakWeb.Web.Infrastructure;
using PayTrakWeb.Web.Models;

namespace PayTrakWeb.Web.Controllers;

public sealed class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        if (string.Equals(HttpContext.Session.GetString(SessionKeys.IsAuthenticated), "true", StringComparison.Ordinal))
        {
            return RedirectToAction("Index", "Home");
        }

        ViewData["HideNavigation"] = true;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(LoginViewModel model)
    {
        ViewData["HideNavigation"] = true;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (model.Username == "protel" && model.Password == "protel@123")
        {
            HttpContext.Session.SetString(SessionKeys.IsAuthenticated, "true");
            HttpContext.Session.SetString(SessionKeys.Username, model.Username);
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Invalid username or password.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Account");
    }
}
