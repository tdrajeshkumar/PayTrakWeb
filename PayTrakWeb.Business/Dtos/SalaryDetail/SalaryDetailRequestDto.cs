using PayTrakWeb.Common.Models;

namespace PayTrakWeb.Business.Dtos.SalaryDetail;

public sealed class SalaryDetailRequestDto
{
    public int PayGroupId { get; set; }

    public SalaryProcessingMode Mode { get; set; }

    public bool IsSelectedEmployeesOnly { get; set; }

    public DateTime WagePeriodFrom { get; set; }

    public DateTime WagePeriodTo { get; set; }

    public List<string> EmployeeCodes { get; set; } = [];
}
