using Microsoft.AspNetCore.Mvc.Rendering;

namespace PayTrakWeb.Web.ViewModels.Employees;

public sealed class EmployeeLookupViewModel
{
    public IReadOnlyList<SelectListItem> ActiveStatuses { get; init; } = [];
    public IReadOnlyList<SelectListItem> Titles { get; init; } = [];
    public IReadOnlyList<SelectListItem> PayModes { get; init; } = [];
    public IReadOnlyList<SelectListItem> Banks { get; init; } = [];
    public IReadOnlyList<SelectListItem> ProcessStatuses { get; init; } = [];
    public IReadOnlyList<SelectListItem> PayGroups { get; init; } = [];
    public IReadOnlyList<SelectListItem> LeaveGroups { get; init; } = [];
    public IReadOnlyList<SelectListItem> Departments { get; init; } = [];
    public IReadOnlyList<SelectListItem> Designations { get; init; } = [];
    public IReadOnlyList<SelectListItem> Levels { get; init; } = [];
    public IReadOnlyList<SelectListItem> Categories { get; init; } = [];
    public IReadOnlyList<SelectListItem> CostCenters { get; init; } = [];
    public IReadOnlyList<SelectListItem> Locations { get; init; } = [];
    public IReadOnlyList<SelectListItem> Divisions { get; init; } = [];
    public IReadOnlyList<SelectListItem> States { get; init; } = [];
    public IReadOnlyList<SelectListItem> PtLocations { get; init; } = [];
    public IReadOnlyList<SelectListItem> TdsLocations { get; init; } = [];
    public IReadOnlyList<SelectListItem> MaritalStatuses { get; init; } = [];
    public IReadOnlyList<SelectListItem> Grades { get; init; } = [];
}
