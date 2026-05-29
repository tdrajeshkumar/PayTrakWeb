namespace PayTrakWeb.Business.Execution.Communication.Models;

public sealed class EmployeeCommunicationDistributionPackage
{
    public string FileName { get; init; } = string.Empty;

    public string ContentType { get; init; } = string.Empty;

    public byte[] Content { get; init; } = [];

    public int RecipientCount { get; init; }
}
