namespace PayTrakWeb.Business.Dtos.SalaryDetail;

public sealed class SalaryDetailEmployeeDto
{
    public string EmpCode { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public bool Selected { get; set; }
}
