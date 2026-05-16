namespace PayTrakWeb.Business.Dtos.SalaryDetail;

public sealed class SalaryDetailGridDto
{
    public string EmpCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public Dictionary<string, decimal?> Components { get; set; } = [];
}
