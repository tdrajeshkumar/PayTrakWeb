using PayTrakWeb.Common.Models;

namespace PayTrakWeb.Business.Dtos.SalaryDetail;

public sealed class SalaryDetailSaveRequestDto
{
    public int PayGroupId { get; set; }

    public SalaryProcessingMode Mode { get; set; }

    public List<string> EmployeeCodes { get; set; } = [];
}
