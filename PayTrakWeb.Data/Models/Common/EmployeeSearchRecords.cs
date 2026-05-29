namespace PayTrakWeb.Data.Models.Common;

public sealed class EmployeeSearchRecord
{
    public int Id { get; init; }

    public string EmployeeCode { get; init; } = string.Empty;

    public string EmployeeName { get; init; } = string.Empty;
}

public sealed class EmployeeFilterValueRecord
{
    public string Value { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;
}
