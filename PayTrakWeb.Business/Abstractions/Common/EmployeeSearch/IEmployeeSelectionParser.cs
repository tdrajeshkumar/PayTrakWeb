using PayTrakWeb.Business.Dtos.Common.EmployeeSearch;

namespace PayTrakWeb.Business.Abstractions.Common.EmployeeSearch;

public interface IEmployeeSelectionParser
{
    IReadOnlyList<string> Parse(string? rawEmployeeCodes);

    IReadOnlyList<string> Normalize(IReadOnlyCollection<string>? employeeCodes);

    EmployeeScopeMode NormalizeScopeMode(string? scopeMode);
}
