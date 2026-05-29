namespace PayTrakWeb.Data.Models.Utilities;

public sealed class TaxSheetFilterValueRecord
{
    public string Value { get; set; } = string.Empty;

    public string Label { get; set; } = string.Empty;
}

public sealed class TaxSheetEmployeeFilterRecord
{
    public string SelectionMode { get; set; } = string.Empty;

    public IReadOnlyCollection<string> EmployeeCodes { get; set; } = [];

    public string? FilterColumn { get; set; }

    public string? FilterValue { get; set; }

    public DateTime WagePeriodStartDate { get; set; }
}

public sealed class TaxSheetEmployeeRecord
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;
}

public sealed class TaxHeaderMetadataRecord
{
    public string ShortName { get; set; } = string.Empty;

    public string ComponentType { get; set; } = string.Empty;

    public decimal SequenceOrder { get; set; }

    public bool TaxSheet { get; set; }

    public bool OneTimeTax { get; set; }

    public bool TaxArrear { get; set; }
}

public sealed class TabularDataRecord
{
    public IReadOnlyList<string> Columns { get; set; } = [];

    public IReadOnlyList<IReadOnlyDictionary<string, string>> Rows { get; set; } = [];
}

public sealed class TaxSheetEmployeeSummaryRecord
{
    public string EmployeeCode { get; set; } = string.Empty;

    public string EmployeeName { get; set; } = string.Empty;

    public string Designation { get; set; } = string.Empty;

    public string PanNumber { get; set; } = string.Empty;

    public string Gender { get; set; } = string.Empty;

    public string DateOfJoining { get; set; } = string.Empty;

    public string DateOfLeaving { get; set; } = string.Empty;
}

public sealed class TaxSheetGrossSalaryRowRecord
{
    public string Description { get; set; } = string.Empty;

    public IReadOnlyDictionary<string, decimal?> MonthValues { get; set; } = new Dictionary<string, decimal?>(StringComparer.OrdinalIgnoreCase);

    public decimal? GrossSalary { get; set; }
}

public sealed class TaxSheetDetailRowRecord
{
    public string Label1 { get; set; } = string.Empty;

    public decimal? Amount1 { get; set; }

    public string Label2 { get; set; } = string.Empty;

    public decimal? Amount2 { get; set; }

    public string Label3 { get; set; } = string.Empty;

    public decimal? Amount3 { get; set; }

    public string Label4 { get; set; } = string.Empty;

    public string TextOrAmount4 { get; set; } = string.Empty;
}

public sealed class TaxSheetWorkbookDataRecord
{
    public string PayGroupName { get; set; } = string.Empty;

    public string CurrentYearLabel { get; set; } = string.Empty;

    public TaxSheetEmployeeSummaryRecord EmployeeSummary { get; set; } = new();

    public IReadOnlyList<TaxSheetGrossSalaryRowRecord> GrossSalaryRows { get; set; } = [];

    public IReadOnlyList<TaxSheetDetailRowRecord> DetailRows { get; set; } = [];
}
