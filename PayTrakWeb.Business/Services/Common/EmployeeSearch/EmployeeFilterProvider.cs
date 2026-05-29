using PayTrakWeb.Business.Abstractions.Common.EmployeeSearch;
using PayTrakWeb.Business.Dtos.Common.EmployeeSearch;
using PayTrakWeb.Data.Abstractions.Common;

namespace PayTrakWeb.Business.Services.Common.EmployeeSearch;

public sealed class EmployeeFilterProvider : IEmployeeFilterProvider
{
    private static readonly IReadOnlyList<EmployeeFilterOption> FilterOptions =
    [
        new() { Key = string.Empty, Label = "SELECT" },
        new() { Key = "BANK", Label = "BANK" },
        new() { Key = "CATEGORY", Label = "CATEGORY" },
        new() { Key = "COSTCENTRE", Label = "COSTCENTRE" },
        new() { Key = "DEPARTMENT", Label = "DEPARTMENT" },
        new() { Key = "DESIGNATION", Label = "DESIGNATION" },
        new() { Key = "DIVISION", Label = "DIVISION" },
        new() { Key = "GRADE", Label = "GRADE" },
        new() { Key = "TDS LOCATION", Label = "TDS LOCATION" },
        new() { Key = "LEVEL", Label = "LEVEL" },
        new() { Key = "LOCATION", Label = "LOCATION" },
        new() { Key = "PAYMODE", Label = "PAYMODE" },
        new() { Key = "PROCESS STATUS", Label = "PROCESS STATUS" },
        new() { Key = "LEAVE GROUP", Label = "LEAVE GROUP" }
    ];

    private readonly IEmployeeSearchRepository _repository;

    public EmployeeFilterProvider(IEmployeeSearchRepository repository)
    {
        _repository = repository;
    }

    public IReadOnlyList<EmployeeFilterOption> GetFilterOptions() => FilterOptions;

    public async Task<IReadOnlyList<EmployeeFilterValue>> GetFilterValuesAsync(
        string? filterKey,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filterKey))
        {
            return [];
        }

        return (await _repository.GetFilterValuesAsync(filterKey.Trim(), cancellationToken).ConfigureAwait(false))
            .Select(item => new EmployeeFilterValue
            {
                Value = item.Value,
                Label = item.Label
            })
            .ToList();
    }
}
