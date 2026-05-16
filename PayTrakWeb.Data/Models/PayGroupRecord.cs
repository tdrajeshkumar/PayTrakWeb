namespace PayTrakWeb.Data.Models;

public sealed class PayGroupRecord
{
    public int Id { get; set; }
    public string ShortName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime WageFrom { get; set; }
    public DateTime WageTo { get; set; }
    public DateTime AttendanceFrom { get; set; }
    public DateTime AttendanceTo { get; set; }
    public string DaysCalculationType { get; set; } = "Standard";
}
