using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PayTrakWeb.Web.Infrastructure;

public sealed class RequireLoginAttribute : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var isAuthenticated = context.HttpContext.Session.GetString(SessionKeys.IsAuthenticated);

        if (!string.Equals(isAuthenticated, "true", StringComparison.Ordinal))
        {
            context.Result = new RedirectToActionResult("Login", "Account", null);
        }
    }
}
