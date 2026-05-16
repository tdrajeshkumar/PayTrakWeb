using Microsoft.AspNetCore.Mvc.Rendering;

namespace PayTrakWeb.Web.ViewModels.Employees;

public sealed class EmployeeViewModel
{
    public IReadOnlyList<SelectListItem> GenderOptions { get; init; } = [];
}
