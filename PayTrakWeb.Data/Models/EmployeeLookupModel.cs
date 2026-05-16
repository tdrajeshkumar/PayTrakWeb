namespace PayTrakWeb.Data.Models;

public sealed class EmployeeLookupModel
{
    public IReadOnlyList<LookupItemModel> ActiveStatuses { get; set; } = [];
    public IReadOnlyList<LookupItemModel> Titles { get; set; } = [];
    public IReadOnlyList<LookupItemModel> PayModes { get; set; } = [];
    public IReadOnlyList<LookupItemModel> Banks { get; set; } = [];
    public IReadOnlyList<LookupItemModel> ProcessStatuses { get; set; } = [];
    public IReadOnlyList<LookupItemModel> PayGroups { get; set; } = [];
    public IReadOnlyList<LookupItemModel> LeaveGroups { get; set; } = [];
    public IReadOnlyList<LookupItemModel> Departments { get; set; } = [];
    public IReadOnlyList<LookupItemModel> Designations { get; set; } = [];
    public IReadOnlyList<LookupItemModel> Levels { get; set; } = [];
    public IReadOnlyList<LookupItemModel> Categories { get; set; } = [];
    public IReadOnlyList<LookupItemModel> CostCenters { get; set; } = [];
    public IReadOnlyList<LookupItemModel> Locations { get; set; } = [];
    public IReadOnlyList<LookupItemModel> Divisions { get; set; } = [];
    public IReadOnlyList<LookupItemModel> States { get; set; } = [];
    public IReadOnlyList<LookupItemModel> PtLocations { get; set; } = [];
    public IReadOnlyList<LookupItemModel> TdsLocations { get; set; } = [];
    public IReadOnlyList<LookupItemModel> MaritalStatuses { get; set; } = [];
    public IReadOnlyList<LookupItemModel> Grades { get; set; } = [];
}
