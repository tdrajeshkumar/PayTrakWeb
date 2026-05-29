using PayTrakWeb.Business.Execution.Communication.Enums;
using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.Communication;

public sealed class EmployeeCommunicationWorkspaceViewModel
{
    public string Section { get; set; } = "Utilities";

    public string Title { get; set; } = "Mail Employees";

    public int PayGroupId { get; set; }

    public int WageMonth { get; set; }

    public int WageYear { get; set; }

    public string SelectionMode { get; set; } = "Selection";

    public EmployeeCommunicationDocumentType DocumentType { get; set; } = EmployeeCommunicationDocumentType.Payslip;

    public EmployeeCommunicationMessageMode MessageMode { get; set; } = EmployeeCommunicationMessageMode.Common;

    public string Subject { get; set; } = string.Empty;

    public string Body { get; set; } = string.Empty;

    public IReadOnlyList<string> SelectedEmployeeCodes { get; set; } = [];

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public IReadOnlyList<EmployeeCommunicationRecipientViewModel> Recipients { get; set; } = [];

    public EmployeeCommunicationExecutionViewModel Execution { get; set; } = new();

    public string? StatusMessage { get; set; }
}

public sealed class EmployeeCommunicationRecipientViewModel
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public bool IsSelected { get; set; }
}

public sealed class EmployeeCommunicationExecutionViewModel
{
    public string ExecutionKey { get; set; } = string.Empty;

    public string Renderer { get; set; } = string.Empty;

    public string DistributionStrategy { get; set; } = string.Empty;

    public string SessionScope { get; set; } = string.Empty;

    public string ResolvedWageDateFrom { get; set; } = string.Empty;

    public string ResolvedWageDateTo { get; set; } = string.Empty;
}
