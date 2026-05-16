namespace PayTrakWeb.Business.Dtos.SalaryDetail;

public sealed class SalaryDetailSearchResultDto
{
    public SalaryDetailModeConfigDto Configuration { get; set; } = new();

    public string PayGroupDescription { get; set; } = string.Empty;

    public DateTime? WageFrom { get; set; }

    public DateTime? WageTo { get; set; }

    public List<SalaryDetailEmployeeDto> Employees { get; set; } = [];

    public List<string> ComponentDefinitions { get; set; } = [];
}
