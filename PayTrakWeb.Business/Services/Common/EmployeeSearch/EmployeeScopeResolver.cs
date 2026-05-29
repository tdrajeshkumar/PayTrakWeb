using PayTrakWeb.Business.Abstractions.Common.EmployeeSearch;
using PayTrakWeb.Business.Dtos.Common.EmployeeSearch;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions.Common;

namespace PayTrakWeb.Business.Services.Common.EmployeeSearch;

public sealed class EmployeeScopeResolver : IEmployeeScopeResolver
{
    private readonly IEmployeeSearchRepository _repository;
    private readonly IEmployeeSelectionParser _selectionParser;

    public EmployeeScopeResolver(
        IEmployeeSearchRepository repository,
        IEmployeeSelectionParser selectionParser)
    {
        _repository = repository;
        _selectionParser = selectionParser;
    }

    public async Task<EmployeeSearchResult> ResolveAsync(
        EmployeeSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        Validate(request);

        var normalizedCodes = request.EmployeeCodes.Count > 0
            ? _selectionParser.Normalize(request.EmployeeCodes)
            : _selectionParser.Parse(request.EmployeeCodesRaw);

        var rows = await _repository.SearchAsync(
            request.PayGroupId,
            ToRepositorySelectionMode(request.ScopeMode),
            normalizedCodes,
            request.FilterKey,
            request.FilterValue,
            request.SearchText,
            request.ActiveOnly,
            request.ActiveStatusId,
            cancellationToken).ConfigureAwait(false);

        return new EmployeeSearchResult
        {
            NormalizedEmployeeCodes = normalizedCodes,
            Employees = rows.Select(item => new EmployeeSearchEmployee
            {
                Id = item.Id,
                EmployeeCode = item.EmployeeCode,
                EmployeeName = item.EmployeeName
            }).ToList()
        };
    }

    private static void Validate(EmployeeSearchRequest request)
    {
        if (request.PayGroupId <= 0)
        {
            throw new AppException("Select a pay group before loading employees.");
        }

        if (request.ScopeMode == EmployeeScopeMode.SelectedEmployees
            && request.EmployeeCodes.Count == 0
            && string.IsNullOrWhiteSpace(request.EmployeeCodesRaw))
        {
            throw new AppException("Enter one or more employee codes for selected employee mode.");
        }

        if (request.ScopeMode == EmployeeScopeMode.FilterWith)
        {
            if (string.IsNullOrWhiteSpace(request.FilterKey))
            {
                throw new AppException("Select a filter before refreshing the employee list.");
            }

            if (string.IsNullOrWhiteSpace(request.FilterValue))
            {
                throw new AppException("Select a filter value before refreshing the employee list.");
            }
        }
    }

    private static string ToRepositorySelectionMode(EmployeeScopeMode scopeMode)
    {
        return scopeMode switch
        {
            EmployeeScopeMode.SelectedEmployees => "Selection",
            EmployeeScopeMode.FilterWith => "Filter",
            _ => "All"
        };
    }
}
