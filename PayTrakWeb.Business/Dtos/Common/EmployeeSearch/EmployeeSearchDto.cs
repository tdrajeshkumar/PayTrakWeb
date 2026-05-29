namespace PayTrakWeb.Business.Dtos.Common.EmployeeSearch;

public enum EmployeeScopeMode
{
    All = 0,
    SelectedEmployees = 1,
    FilterWith = 2
}

public sealed class EmployeeSearchRequest
{
    public int PayGroupId { get; init; }

    public EmployeeScopeMode ScopeMode { get; init; } = EmployeeScopeMode.All;

    public IReadOnlyCollection<string> EmployeeCodes { get; init; } = [];

    public string? EmployeeCodesRaw { get; init; }

    public string? FilterKey { get; init; }

    public string? FilterValue { get; init; }

    public string? SearchText { get; init; }

    public bool ActiveOnly { get; init; } = true;

    public int? ActiveStatusId { get; init; }
}

public sealed class EmployeeSearchResult
{
    public IReadOnlyList<EmployeeSearchEmployee> Employees { get; init; } = [];

    public IReadOnlyList<string> NormalizedEmployeeCodes { get; init; } = [];

    public int TotalCount => Employees.Count;
}

public sealed class EmployeeSearchEmployee
{
    public int Id { get; init; }

    public string EmployeeCode { get; init; } = string.Empty;

    public string EmployeeName { get; init; } = string.Empty;
}

public sealed class EmployeeFilterOption
{
    public string Key { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;
}

public sealed class EmployeeFilterValue
{
    public string Value { get; init; } = string.Empty;

    public string Label { get; init; } = string.Empty;
}
