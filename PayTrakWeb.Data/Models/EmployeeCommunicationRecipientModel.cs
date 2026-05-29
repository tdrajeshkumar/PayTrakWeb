namespace PayTrakWeb.Data.Models;

public sealed class EmployeeCommunicationRecipientModel
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int PayGroupId { get; set; }
}
