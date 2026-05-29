using PayTrakWeb.Business.Execution.Communication.Enums;

namespace PayTrakWeb.Business.Execution.Communication.Models;

public sealed class EmployeeCommunicationWorkspaceRequest
{
    public int? PayGroupId { get; init; }

    public int WageMonth { get; init; }

    public int WageYear { get; init; }

    public string SelectionMode { get; init; } = "Selection";

    public EmployeeCommunicationDocumentType DocumentType { get; init; } = EmployeeCommunicationDocumentType.Payslip;

    public EmployeeCommunicationMessageMode MessageMode { get; init; } = EmployeeCommunicationMessageMode.Common;

    public string Subject { get; init; } = string.Empty;

    public string Body { get; init; } = string.Empty;

    public IReadOnlyList<string> EmployeeCodes { get; init; } = Array.Empty<string>();

    public string OwnerId { get; init; } = string.Empty;
}
