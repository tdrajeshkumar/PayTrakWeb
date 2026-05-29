using PayTrakWeb.Web.ViewModels.Transactions;

namespace PayTrakWeb.Web.ViewModels.SalaryWorkspace;

public sealed class SalaryWorkspaceViewModel
{
    public string Title { get; set; } = "Salary Workspace";

    public string Section { get; set; } = "Salary";

    public string SelectedModuleKey { get; set; } = string.Empty;

    public int SelectedPayGroupId { get; set; }

    public DateTime? WageDateFrom { get; set; }

    public DateTime? WageDateTo { get; set; }

    public IReadOnlyList<SalaryWorkspaceModuleViewModel> Modules { get; set; } = [];

    public IReadOnlyList<TransactionPayGroupOptionViewModel> PayGroups { get; set; } = [];

    public SalaryWorkspaceHybridContextViewModel? HybridContext { get; set; }

    public SalaryWorkspaceModuleViewModel CurrentModule =>
        Modules.FirstOrDefault(item => string.Equals(item.Key, SelectedModuleKey, StringComparison.OrdinalIgnoreCase))
        ?? Modules.First();
}

public sealed class SalaryWorkspaceModuleViewModel
{
    public string Key { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string WorkspaceMode { get; set; } = string.Empty;

    public string? ImportType { get; set; }

    public string? ManualEntryUrl { get; set; }

    public string? BulkImportUrl { get; set; }

    public string? ReviewUrl { get; set; }

    public string? HistoryUrl { get; set; }

    public IReadOnlyList<SalaryWorkspaceActionLinkViewModel> RelatedSurfaces { get; set; } = [];

    public bool SupportsManualEntry => !string.IsNullOrWhiteSpace(ManualEntryUrl);

    public bool SupportsBulkImport => !string.IsNullOrWhiteSpace(BulkImportUrl);

    public bool SupportsReview => !string.IsNullOrWhiteSpace(ReviewUrl);

    public bool SupportsHistory => !string.IsNullOrWhiteSpace(HistoryUrl);
}

public sealed class SalaryWorkspaceActionLinkViewModel
{
    public string Label { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;
}

public sealed class SalaryWorkspaceHybridContextViewModel
{
    public string ImportType { get; set; } = string.Empty;

    public string DisplayName { get; set; } = string.Empty;

    public string SchemaBuilder { get; set; } = string.Empty;

    public string ExecutionKey { get; set; } = string.Empty;

    public string ExecutionMode { get; set; } = string.Empty;

    public string SessionScope { get; set; } = string.Empty;

    public string SourceShape { get; set; } = string.Empty;

    public string ChangeMode { get; set; } = string.Empty;

    public bool SupportsEditMode { get; set; }

    public bool SupportsRevisionMode { get; set; }

    public bool SupportsDirectPersistence { get; set; }

    public bool SupportsStaging { get; set; }

    public DateTime? ResolvedWageDateFrom { get; set; }

    public DateTime? ResolvedWageDateTo { get; set; }

    public int EmployeeCount { get; set; }

    public int ComponentCount { get; set; }

    public IReadOnlyList<string> RequiredHeaders { get; set; } = [];

    public IReadOnlyList<SalaryWorkspaceHybridColumnViewModel> Columns { get; set; } = [];

    public IReadOnlyList<SalaryWorkspaceHybridComponentViewModel> Components { get; set; } = [];
}

public sealed class SalaryWorkspaceHybridColumnViewModel
{
    public string ColumnKey { get; set; } = string.Empty;

    public string HeaderText { get; set; } = string.Empty;

    public string? ComponentCode { get; set; }

    public bool IsRequired { get; set; }

    public bool IsReviewOnly { get; set; }

    public bool IsDynamicComponent { get; set; }

    public bool AllowNegative { get; set; }

    public int DecimalPrecision { get; set; }
}

public sealed class SalaryWorkspaceHybridComponentViewModel
{
    public string ComponentCode { get; set; } = string.Empty;

    public string ComponentName { get; set; } = string.Empty;

    public string HeaderText { get; set; } = string.Empty;

    public int DisplayOrder { get; set; }

    public bool AllowNegative { get; set; }

    public int DecimalPrecision { get; set; }
}
