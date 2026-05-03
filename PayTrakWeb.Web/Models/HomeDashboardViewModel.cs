using PayTrakWeb.Business.Dtos;

namespace PayTrakWeb.Web.Models;

public sealed class HomeDashboardViewModel
{
    public int EmployeeCount { get; init; }
    public int ActiveCount { get; init; }
    public IReadOnlyList<EmployeeDto> Employees { get; init; } = [];
}
