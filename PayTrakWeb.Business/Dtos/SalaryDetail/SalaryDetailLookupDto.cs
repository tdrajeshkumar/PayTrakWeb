using PayTrakWeb.Common.Models;

namespace PayTrakWeb.Business.Dtos.SalaryDetail;

public sealed class SalaryDetailLookupDto
{
    public SalaryProcessingMode Mode { get; set; }

    public SalaryDetailModeConfigDto Configuration { get; set; } = new();

    public List<LookupItemDto> PayGroups { get; set; } = [];

    public int PayGroupId { get; set; }

    public string PayGroupDescription { get; set; } = string.Empty;

    public DateTime? WageFrom { get; set; }

    public DateTime? WageTo { get; set; }

    public List<string> ComponentDefinitions { get; set; } = [];
}
