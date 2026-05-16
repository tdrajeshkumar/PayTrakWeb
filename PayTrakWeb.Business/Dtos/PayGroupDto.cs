namespace PayTrakWeb.Business.Dtos;

public class PayGroupDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string ShortName { get; set; } = string.Empty;

    public string WageDateFrom { get; set; } = string.Empty;

    public string WageDateTo { get; set; } = string.Empty;

    public string AttDateFrom { get; set; } = string.Empty;

    public string AttDateTo { get; set; } = string.Empty;

    public string WageCalType { get; set; } = string.Empty;

    public string FixedDays { get; set; } = string.Empty;

    public string ProcessMonth { get; set; } = string.Empty;

    public List<int> ComponentIds { get; set; } = new();
}
