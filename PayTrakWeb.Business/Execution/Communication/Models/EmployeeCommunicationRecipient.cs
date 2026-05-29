namespace PayTrakWeb.Business.Execution.Communication.Models;

public sealed class EmployeeCommunicationRecipient
{
    public int Id { get; init; }

    public string EmployeeCode { get; init; } = string.Empty;

    public string EmployeeName { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public int PayGroupId { get; init; }
}
