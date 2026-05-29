using PayTrakWeb.Business.Dtos.Transactions.Grid;

namespace PayTrakWeb.Business.Dtos.Transactions;

public sealed class TransactionWorkspaceDto
{
    public TransactionModuleConfigurationDto Configuration { get; set; } = new();

    public TransactionFilterDto Filter { get; set; } = new();

    public List<TransactionEmployeeDto> Employees { get; set; } = [];

    public int TotalRecords { get; set; }

    public int SelectedRecords { get; set; }

    public TransactionGridResultDto Grid { get; set; } = new();

    public bool HasDirtyRows { get; set; }

    public int DirtyRowCount { get; set; }

    public string GridStateSnapshotJson { get; set; } = "{}";

    public string WorkflowMode { get; set; } = string.Empty;

    public bool SupportsInlineEditing { get; set; }

    public bool SupportsImportWorkflow { get; set; }

    public bool SupportsDirectPersistence { get; set; }
}
