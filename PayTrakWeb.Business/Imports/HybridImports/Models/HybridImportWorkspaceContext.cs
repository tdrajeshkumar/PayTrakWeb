using PayTrakWeb.Business.Dtos.Transactions;
using PayTrakWeb.Business.Execution.Enums;
using PayTrakWeb.Business.Execution.Operational.Enums;
using PayTrakWeb.Business.Imports.Enums;

namespace PayTrakWeb.Business.Imports.HybridImports.Models;

public sealed class HybridImportWorkspaceContext
{
    public string ImportType { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public WorkflowFamily WorkflowFamily { get; set; }

    public WorkspaceHostType WorkspaceHostType { get; set; }

    public ChangeMode ChangeMode { get; set; }

    public OperationalExecutionMode ExecutionMode { get; set; }

    public string ExecutionKey { get; set; } = string.Empty;

    public SessionScope SessionScope { get; set; }

    public string SchemaBuilder { get; set; } = string.Empty;

    public HybridImportSourceShape SourceShape { get; set; }

    public bool SupportsRevisionMode { get; set; }

    public bool SupportsEditMode { get; set; }

    public bool SupportsDirectPersistence { get; set; }

    public bool SupportsStaging { get; set; }

    public bool PeriodManagedByPayGroup { get; set; }

    public DateTime? ResolvedWageDateFrom { get; set; }

    public DateTime? ResolvedWageDateTo { get; set; }

    public TransactionModuleType? TransactionModuleType { get; set; }

    public string Title { get; set; } = string.Empty;
}
