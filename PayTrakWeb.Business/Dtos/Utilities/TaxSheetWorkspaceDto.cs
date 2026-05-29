namespace PayTrakWeb.Business.Dtos.Utilities;

public enum TaxWorkspaceEmployeeSelectionMode
{
    All = 0,
    SelectedEmployees = 1,
    FilterWith = 2
}

public sealed class TaxWorkspaceRequest
{
    public int PayGroupId { get; init; }

    public int WageMonth { get; init; }

    public int WageYear { get; init; }

    public bool ShowInactive { get; init; }

    public TaxWorkspaceEmployeeSelectionMode SelectionMode { get; init; } = TaxWorkspaceEmployeeSelectionMode.All;

    public IReadOnlyCollection<string> EmployeeCodes { get; init; } = [];

    public string? FilterKey { get; init; }

    public string? FilterValue { get; init; }

    public string? CurrentEmployeeCode { get; init; }
}

public sealed class TaxFilterOptionDto
{
    public string Key { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;
}

public sealed class TaxFilterValueDto
{
    public string Value { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;
}

public sealed class TaxWorkspaceEmployeeDto
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;
}

public sealed class TaxHeaderMetadataDto
{
    public string Key { get; init; } = string.Empty;

    public string DisplayLabel { get; init; } = string.Empty;

    public string ComponentType { get; init; } = string.Empty;

    public int Order { get; init; }

    public bool VisibleInTaxSheet { get; init; }

    public bool IsOneTime { get; init; }

    public bool IsArrear { get; init; }

    public string SectionKey { get; init; } = string.Empty;
}

public sealed class TaxSheetFieldDto
{
    public string Key { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;

    public decimal? Amount { get; set; }

    public string TextValue { get; set; } = string.Empty;
}

public sealed class TaxSheetSectionDto
{
    public string Key { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public IReadOnlyList<TaxSheetFieldDto> Fields { get; set; } = [];
}

public sealed class TaxRegisterResultDto
{
    public IReadOnlyList<string> Columns { get; set; } = [];

    public IReadOnlyList<IReadOnlyDictionary<string, string>> Rows { get; set; } = [];
}

public sealed class TaxSheetGrossSalaryRowDto
{
    public string Description { get; set; } = string.Empty;

    public IReadOnlyDictionary<string, decimal?> MonthValues { get; set; } = new Dictionary<string, decimal?>(StringComparer.OrdinalIgnoreCase);

    public decimal? GrossSalary { get; set; }
}

public sealed class TaxSheetPreviewDto
{
    public string PayGroupName { get; set; } = string.Empty;

    public string CurrentYearLabel { get; set; } = string.Empty;

    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public string Designation { get; set; } = string.Empty;

    public string PanNumber { get; set; } = string.Empty;

    public string Gender { get; set; } = string.Empty;

    public string DateOfJoining { get; set; } = string.Empty;

    public string DateOfLeaving { get; set; } = string.Empty;

    public IReadOnlyList<TaxSheetGrossSalaryRowDto> GrossSalaryRows { get; set; } = [];

    public IReadOnlyList<TaxSheetSectionDto> Sections { get; set; } = [];
}

public sealed class TaxSheetGeneratedFileDto
{
    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    public byte[] Content { get; set; } = [];
}

public sealed class TaxSheetWorkspaceDto
{
    public IReadOnlyList<TaxFilterOptionDto> FilterOptions { get; set; } = [];

    public IReadOnlyList<TaxFilterValueDto> FilterValues { get; set; } = [];

    public IReadOnlyList<TaxWorkspaceEmployeeDto> Employees { get; set; } = [];

    public TaxRegisterResultDto? RegisterResult { get; set; }

    public TaxSheetPreviewDto? TaxSheetPreview { get; set; }
}
