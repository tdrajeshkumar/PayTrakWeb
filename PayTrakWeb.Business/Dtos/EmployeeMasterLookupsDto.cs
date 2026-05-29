namespace PayTrakWeb.Business.Dtos;

public sealed class EmployeeMasterLookupsDto
{
    public IReadOnlyList<LookupItemDto> ActiveStatuses { get; init; } = [];
    public IReadOnlyList<LookupItemDto> Titles { get; init; } = [];
    public IReadOnlyList<LookupItemDto> PayModes { get; init; } = [];
    public IReadOnlyList<LookupItemDto> Banks { get; init; } = [];
    public IReadOnlyList<LookupItemDto> ProcessStatuses { get; init; } = [];
    public IReadOnlyList<LookupItemDto> PayGroups { get; init; } = [];
    public IReadOnlyList<LookupItemDto> LeaveGroups { get; init; } = [];
    public IReadOnlyList<LookupItemDto> Departments { get; init; } = [];
    public IReadOnlyList<LookupItemDto> Designations { get; init; } = [];
    public IReadOnlyList<LookupItemDto> Levels { get; init; } = [];
    public IReadOnlyList<LookupItemDto> Categories { get; init; } = [];
    public IReadOnlyList<LookupItemDto> CostCenters { get; init; } = [];
    public IReadOnlyList<LookupItemDto> Locations { get; init; } = [];
    public IReadOnlyList<LookupItemDto> Divisions { get; init; } = [];
    public IReadOnlyList<LookupItemDto> States { get; init; } = [];
    public IReadOnlyList<LookupItemDto> PtLocations { get; init; } = [];
    public IReadOnlyList<LookupItemDto> TdsLocations { get; init; } = [];
    public IReadOnlyList<LookupItemDto> MaritalStatuses { get; init; } = [];
    public IReadOnlyList<LookupItemDto> Grades { get; init; } = [];
}
