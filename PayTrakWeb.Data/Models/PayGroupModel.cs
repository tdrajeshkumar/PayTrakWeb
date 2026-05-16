namespace PayTrakWeb.Data.Models;

public class PayGroupModel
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
}
