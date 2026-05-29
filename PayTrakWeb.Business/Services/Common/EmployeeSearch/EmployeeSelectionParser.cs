using PayTrakWeb.Business.Abstractions.Common.EmployeeSearch;
using PayTrakWeb.Business.Dtos.Common.EmployeeSearch;

namespace PayTrakWeb.Business.Services.Common.EmployeeSearch;

public sealed class EmployeeSelectionParser : IEmployeeSelectionParser
{
    public IReadOnlyList<string> Parse(string? rawEmployeeCodes)
    {
        return Normalize((rawEmployeeCodes ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }

    public IReadOnlyList<string> Normalize(IReadOnlyCollection<string>? employeeCodes)
    {
        return (employeeCodes ?? [])
            .Select(item => item.Trim())
            .Where(item => !string.IsNullOrWhiteSpace(item))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(item => item, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public EmployeeScopeMode NormalizeScopeMode(string? scopeMode)
    {
        return (scopeMode ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "selection" or "selectedemployees" or "selected-employees" => EmployeeScopeMode.SelectedEmployees,
            "filter" or "filterwith" or "filter-with" => EmployeeScopeMode.FilterWith,
            _ => EmployeeScopeMode.All
        };
    }
}
