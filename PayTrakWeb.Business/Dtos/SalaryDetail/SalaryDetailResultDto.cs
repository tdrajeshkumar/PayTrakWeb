namespace PayTrakWeb.Business.Dtos.SalaryDetail;

public sealed class SalaryDetailResultDto
{
    public List<SalaryDetailEmployeeDto> Employees { get; set; } = [];

    public List<SalaryDetailGridDto> SalaryDetails { get; set; } = [];
}
