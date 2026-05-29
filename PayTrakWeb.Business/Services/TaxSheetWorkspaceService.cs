using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using PayTrakWeb.Business.Abstractions;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Common.Exceptions;
using PayTrakWeb.Data.Abstractions;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Business.Services;

public sealed class TaxSheetWorkspaceService : ITaxSheetWorkspaceService
{
    private static readonly IReadOnlyList<TaxFilterOptionDto> FilterOptions =
    [
        new() { Key = string.Empty, Label = "-- SELECT FILTER --" },
        new() { Key = "BANK", Label = "BANK" },
        new() { Key = "CATEGORY", Label = "CATEGORY" },
        new() { Key = "COSTCENTRE", Label = "COSTCENTRE" },
        new() { Key = "DEPARTMENT", Label = "DEPARTMENT" },
        new() { Key = "DESIGNATION", Label = "DESIGNATION" },
        new() { Key = "DIVISION", Label = "DIVISION" },
        new() { Key = "GRADE", Label = "GRADE" },
        new() { Key = "TDS LOCATION", Label = "TDS LOCATION" },
        new() { Key = "LEVEL", Label = "LEVEL" },
        new() { Key = "LWF SLAB", Label = "LWF SLAB" },
        new() { Key = "LOCATION", Label = "LOCATION" },
        new() { Key = "PAYMODE", Label = "PAYMODE" },
        new() { Key = "PROCESS STATUS", Label = "PROCESS STATUS" },
        new() { Key = "LEAVE GROUP", Label = "LEAVE GROUP" }
    ];

    private readonly IUtilitiesTaxSheetWorkspaceRepository _workspaceRepository;
    private readonly IUtilitiesTaxRegisterRepository _taxRegisterRepository;
    private readonly IUtilitiesTaxSheetExportRepository _taxSheetExportRepository;
    private readonly ITaxSheetMetadataProvider _metadataProvider;
    private readonly ITaxSheetSectionBuilder _sectionBuilder;
    private readonly IEmployeeLookupService _employeeLookupService;

    public TaxSheetWorkspaceService(
        IUtilitiesTaxSheetWorkspaceRepository workspaceRepository,
        IUtilitiesTaxRegisterRepository taxRegisterRepository,
        IUtilitiesTaxSheetExportRepository taxSheetExportRepository,
        ITaxSheetMetadataProvider metadataProvider,
        ITaxSheetSectionBuilder sectionBuilder,
        IEmployeeLookupService employeeLookupService)
    {
        _workspaceRepository = workspaceRepository;
        _taxRegisterRepository = taxRegisterRepository;
        _taxSheetExportRepository = taxSheetExportRepository;
        _metadataProvider = metadataProvider;
        _sectionBuilder = sectionBuilder;
        _employeeLookupService = employeeLookupService;
    }

    public Task<IReadOnlyList<TaxFilterOptionDto>> GetFilterOptionsAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<TaxFilterOptionDto>>(FilterOptions);

    public async Task<IReadOnlyList<TaxFilterValueDto>> GetFilterValuesAsync(string? filterKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(filterKey))
        {
            return [];
        }

        return (await _workspaceRepository.GetFilterValuesAsync(filterKey.Trim(), cancellationToken).ConfigureAwait(false))
            .Select(item => new TaxFilterValueDto
            {
                Value = item.Value,
                Label = item.Label
            })
            .ToList();
    }

    public async Task<IReadOnlyList<TaxWorkspaceEmployeeDto>> LoadEmployeesAsync(
        TaxWorkspaceRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(request, requireEmployeeSelection: false);
        ValidateSelectionInputs(request, requireCurrentEmployee: false);

        var employees = await _workspaceRepository.GetEmployeesAsync(
            request.PayGroupId,
            request.ShowInactive ? 2 : 1,
            BuildEmployeeFilter(request),
            cancellationToken).ConfigureAwait(false);

        return employees.Select(item => new TaxWorkspaceEmployeeDto
        {
            EmployeeCode = item.EmployeeCode,
            EmployeeName = item.EmployeeName
        }).ToList();
    }

    public async Task<TaxRegisterResultDto> LoadTaxRegisterAsync(
        TaxWorkspaceRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(request, requireEmployeeSelection: true);
        ValidateSelectionInputs(request, requireCurrentEmployee: false);

        var employeeCodesCsv = string.Empty;
        if (request.SelectionMode != TaxWorkspaceEmployeeSelectionMode.All)
        {
            var employees = await LoadEmployeesAsync(request, cancellationToken).ConfigureAwait(false);
            if (employees.Count == 0)
            {
                throw new AppException("Employee list is empty for the selected Tax Register criteria.");
            }

            employeeCodesCsv = string.Join(",", employees.Select(item => item.EmployeeCode));
        }

        var (fromDate, toDate) = ResolvePeriod(request);
        var result = await _taxRegisterRepository.GetTaxRegisterAsync(
            employeeCodesCsv,
            request.PayGroupId,
            fromDate,
            toDate,
            request.WageYear,
            request.ShowInactive ? 2 : 1,
            cancellationToken).ConfigureAwait(false);

        return new TaxRegisterResultDto
        {
            Columns = result.Columns,
            Rows = result.Rows
        };
    }

    public async Task<TaxSheetPreviewDto> LoadTaxSheetPreviewAsync(
        TaxWorkspaceRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateRequest(request, requireEmployeeSelection: false);
        var employee = await ValidateCurrentEmployeeAsync(request, cancellationToken).ConfigureAwait(false);
        var metadata = await _metadataProvider.GetMetadataAsync(request, cancellationToken).ConfigureAwait(false);
        var (fromDate, toDate) = ResolvePeriod(request);
        var workbookData = await _taxSheetExportRepository.GetTaxSheetWorkbookDataAsync(
            employee.EmployeeCode,
            fromDate,
            toDate,
            cancellationToken).ConfigureAwait(false);

        var preview = new TaxSheetPreviewDto
        {
            PayGroupName = workbookData.PayGroupName,
            CurrentYearLabel = workbookData.CurrentYearLabel,
            EmployeeCode = workbookData.EmployeeSummary.EmployeeCode,
            EmployeeName = workbookData.EmployeeSummary.EmployeeName,
            Designation = workbookData.EmployeeSummary.Designation,
            PanNumber = workbookData.EmployeeSummary.PanNumber,
            Gender = workbookData.EmployeeSummary.Gender,
            DateOfJoining = workbookData.EmployeeSummary.DateOfJoining,
            DateOfLeaving = workbookData.EmployeeSummary.DateOfLeaving,
            GrossSalaryRows = workbookData.GrossSalaryRows.Select(item => new TaxSheetGrossSalaryRowDto
            {
                Description = item.Description,
                MonthValues = item.MonthValues,
                GrossSalary = item.GrossSalary
            }).ToList(),
            Sections = BuildRawSections(workbookData)
        };

        preview.Sections = _sectionBuilder.BuildSections(metadata, preview);
        return preview;
    }

    public async Task<TaxSheetGeneratedFileDto> ExportTaxRegisterAsync(
        TaxWorkspaceRequest request,
        string payGroupName,
        CancellationToken cancellationToken = default)
    {
        var result = await LoadTaxRegisterAsync(request, cancellationToken).ConfigureAwait(false);
        var workbook = new XSSFWorkbook();
        var sheet = workbook.CreateSheet("Tax Register");

        var rowIndex = 0;
        sheet.CreateRow(rowIndex++).CreateCell(0).SetCellValue("Tax Register");
        sheet.CreateRow(rowIndex++).CreateCell(0).SetCellValue(string.IsNullOrWhiteSpace(payGroupName) ? $"Pay Group Id: {request.PayGroupId}" : payGroupName);
        sheet.CreateRow(rowIndex++).CreateCell(0).SetCellValue($"{new DateTime(request.WageYear, request.WageMonth, 1):MMM-yyyy}");
        rowIndex++;

        var headerRow = sheet.CreateRow(rowIndex++);
        for (var i = 0; i < result.Columns.Count; i++)
        {
            headerRow.CreateCell(i).SetCellValue(result.Columns[i]);
        }

        foreach (var row in result.Rows)
        {
            var sheetRow = sheet.CreateRow(rowIndex++);
            for (var i = 0; i < result.Columns.Count; i++)
            {
                var column = result.Columns[i];
                sheetRow.CreateCell(i).SetCellValue(row.TryGetValue(column, out var value) ? value : string.Empty);
            }
        }

        AutoSize(sheet, result.Columns.Count);
        return BuildGeneratedFile(workbook, BuildBaseFileName("tax_register", request));
    }

    public async Task<TaxSheetGeneratedFileDto> ExportTaxSheetAsync(
        TaxWorkspaceRequest request,
        CancellationToken cancellationToken = default)
    {
        var preview = await LoadTaxSheetPreviewAsync(request, cancellationToken).ConfigureAwait(false);
        var workbook = new XSSFWorkbook();
        var summarySheet = workbook.CreateSheet("Tax Sheet");

        var rowIndex = 0;
        summarySheet.CreateRow(rowIndex++).CreateCell(0).SetCellValue("Tax Sheet");
        summarySheet.CreateRow(rowIndex++).CreateCell(0).SetCellValue(preview.PayGroupName);
        summarySheet.CreateRow(rowIndex++).CreateCell(0).SetCellValue(preview.CurrentYearLabel);
        rowIndex++;

        rowIndex = WriteEmployeeSummary(summarySheet, preview, rowIndex);
        rowIndex += 2;
        rowIndex = WriteGrossSalary(summarySheet, preview, rowIndex);
        rowIndex += 2;
        WriteSections(summarySheet, preview, rowIndex);

        for (var i = 0; i < 16; i++)
        {
            TryAutoSize(summarySheet, i);
        }

        return BuildGeneratedFile(workbook, BuildBaseFileName("tax_sheet", request, preview.EmployeeCode));
    }

    private static TaxSheetGeneratedFileDto BuildGeneratedFile(XSSFWorkbook workbook, string baseFileName)
    {
        using var stream = new MemoryStream();
        workbook.Write(stream, leaveOpen: true);
        return new TaxSheetGeneratedFileDto
        {
            FileName = $"{baseFileName}_{DateTime.Now:yyyyMMddHHmmss}.xlsx",
            Content = stream.ToArray()
        };
    }

    private static void AutoSize(ISheet sheet, int count)
    {
        for (var i = 0; i < count; i++)
        {
            TryAutoSize(sheet, i);
        }
    }

    private static void TryAutoSize(ISheet sheet, int index)
    {
        try
        {
            sheet.AutoSizeColumn(index);
        }
        catch
        {
            sheet.SetColumnWidth(index, Math.Min(50 * 256, 18 * 256));
        }
    }

    private static int WriteEmployeeSummary(ISheet sheet, TaxSheetPreviewDto preview, int rowIndex)
    {
        foreach (var pair in new Dictionary<string, string>
                 {
                     ["Employee Code"] = preview.EmployeeCode,
                     ["Employee Name"] = preview.EmployeeName,
                     ["Designation"] = preview.Designation,
                     ["PAN"] = preview.PanNumber,
                     ["Gender"] = preview.Gender,
                     ["DOJ"] = preview.DateOfJoining,
                     ["DOL"] = preview.DateOfLeaving
                 })
        {
            var row = sheet.CreateRow(rowIndex++);
            row.CreateCell(0).SetCellValue(pair.Key);
            row.CreateCell(1).SetCellValue(pair.Value);
        }

        return rowIndex;
    }

    private static int WriteGrossSalary(ISheet sheet, TaxSheetPreviewDto preview, int rowIndex)
    {
        if (preview.GrossSalaryRows.Count == 0)
        {
            return rowIndex;
        }

        var months = preview.GrossSalaryRows
            .SelectMany(row => row.MonthValues.Keys)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var header = sheet.CreateRow(rowIndex++);
        header.CreateCell(0).SetCellValue("Gross Salary");
        for (var i = 0; i < months.Count; i++)
        {
            header.CreateCell(i + 1).SetCellValue(months[i]);
        }

        header.CreateCell(months.Count + 1).SetCellValue("Total");

        foreach (var rowItem in preview.GrossSalaryRows)
        {
            var row = sheet.CreateRow(rowIndex++);
            row.CreateCell(0).SetCellValue(rowItem.Description);
            for (var i = 0; i < months.Count; i++)
            {
                if (rowItem.MonthValues.TryGetValue(months[i], out var value) && value.HasValue)
                {
                    row.CreateCell(i + 1).SetCellValue(Convert.ToDouble(value.Value));
                }
            }

            if (rowItem.GrossSalary.HasValue)
            {
                row.CreateCell(months.Count + 1).SetCellValue(Convert.ToDouble(rowItem.GrossSalary.Value));
            }
        }

        return rowIndex;
    }

    private static int WriteSections(ISheet sheet, TaxSheetPreviewDto preview, int rowIndex)
    {
        foreach (var section in preview.Sections)
        {
            var titleRow = sheet.CreateRow(rowIndex++);
            titleRow.CreateCell(0).SetCellValue(section.Title);

            foreach (var field in section.Fields)
            {
                var row = sheet.CreateRow(rowIndex++);
                row.CreateCell(0).SetCellValue(field.Label);
                if (field.Amount.HasValue)
                {
                    row.CreateCell(1).SetCellValue(Convert.ToDouble(field.Amount.Value));
                }
                else
                {
                    row.CreateCell(1).SetCellValue(field.TextValue);
                }
            }

            rowIndex++;
        }

        return rowIndex;
    }

    private IReadOnlyList<TaxSheetSectionDto> BuildRawSections(TaxSheetWorkbookDataRecord workbookData)
    {
        var buckets = new Dictionary<string, List<TaxSheetFieldDto>>(StringComparer.OrdinalIgnoreCase);

        void AddField(string label, decimal? amount, string textValue)
        {
            if (string.IsNullOrWhiteSpace(label))
            {
                return;
            }

            var sectionKey = TaxSheetMetadataProvider.ResolveSectionKey(label);
            if (!buckets.TryGetValue(sectionKey, out var fields))
            {
                fields = [];
                buckets[sectionKey] = fields;
            }

            fields.Add(new TaxSheetFieldDto
            {
                Key = label,
                Label = label,
                Amount = amount,
                TextValue = textValue
            });
        }

        foreach (var row in workbookData.DetailRows)
        {
            AddField(row.Label1, row.Amount1, string.Empty);
            AddField(row.Label2, row.Amount2, string.Empty);
            AddField(row.Label3, row.Amount3, string.Empty);
            AddField(row.Label4, decimal.TryParse(row.TextOrAmount4, out var amount) ? amount : null, row.TextOrAmount4);
        }

        return buckets.Select(item => new TaxSheetSectionDto
        {
            Key = item.Key,
            Title = item.Key,
            Fields = item.Value
        }).ToList();
    }

    private async Task<(string EmployeeCode, string EmployeeName)> ValidateCurrentEmployeeAsync(
        TaxWorkspaceRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.CurrentEmployeeCode))
        {
            throw new AppException("Select one employee before exporting Tax Sheet.");
        }

        var employee = await _employeeLookupService.GetByCodeAsync(
            request.PayGroupId,
            request.CurrentEmployeeCode.Trim(),
            activeOnly: false,
            cancellationToken).ConfigureAwait(false);

        if (employee is null)
        {
            throw new AppException("The selected employee is not available in the selected pay group.");
        }

        return (employee.EmployeeCode, employee.EmployeeName);
    }

    private static (DateTime From, DateTime To) ResolvePeriod(TaxWorkspaceRequest request)
    {
        var from = new DateTime(request.WageYear, request.WageMonth, 1);
        return (from, from.AddMonths(1).AddDays(-1));
    }

    private static string BuildBaseFileName(string prefix, TaxWorkspaceRequest request, string? employeeCode = null)
    {
        return string.IsNullOrWhiteSpace(employeeCode)
            ? $"{prefix}_{request.PayGroupId}_{request.WageYear}_{request.WageMonth:00}"
            : $"{prefix}_{employeeCode}_{request.WageYear}_{request.WageMonth:00}";
    }

    private static void ValidateRequest(TaxWorkspaceRequest request, bool requireEmployeeSelection)
    {
        if (request.PayGroupId <= 0)
        {
            throw new AppException("Select a pay group.");
        }

        if (request.WageMonth is < 1 or > 12)
        {
            throw new AppException("Select a valid period month.");
        }

        if (request.WageYear is < 2000 or > 2100)
        {
            throw new AppException("Select a valid period year.");
        }

        if (requireEmployeeSelection && request.SelectionMode == TaxWorkspaceEmployeeSelectionMode.SelectedEmployees && request.EmployeeCodes.Count == 0)
        {
            throw new AppException("Enter one or more employee codes for the selected employee mode.");
        }
    }

    private static void ValidateSelectionInputs(TaxWorkspaceRequest request, bool requireCurrentEmployee)
    {
        if (request.SelectionMode == TaxWorkspaceEmployeeSelectionMode.FilterWith)
        {
            if (string.IsNullOrWhiteSpace(request.FilterKey))
            {
                throw new AppException("Select a filter before refreshing the employee list.");
            }

            if (string.IsNullOrWhiteSpace(request.FilterValue))
            {
                throw new AppException("Select a filter value before refreshing the employee list.");
            }
        }

        if (requireCurrentEmployee && string.IsNullOrWhiteSpace(request.CurrentEmployeeCode))
        {
            throw new AppException("Select one employee before continuing.");
        }
    }

    private static PayTrakWeb.Data.Models.Utilities.TaxSheetEmployeeFilterRecord BuildEmployeeFilter(TaxWorkspaceRequest request)
    {
        return new PayTrakWeb.Data.Models.Utilities.TaxSheetEmployeeFilterRecord
        {
            SelectionMode = request.SelectionMode switch
            {
                TaxWorkspaceEmployeeSelectionMode.SelectedEmployees => "Selection",
                TaxWorkspaceEmployeeSelectionMode.FilterWith => "Filter",
                _ => "All"
            },
            EmployeeCodes = request.EmployeeCodes,
            FilterColumn = request.FilterKey,
            FilterValue = request.FilterValue,
            WagePeriodStartDate = new DateTime(request.WageYear, request.WageMonth, 1)
        };
    }
}
