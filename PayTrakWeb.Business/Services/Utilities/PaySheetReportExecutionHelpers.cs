using System.Text;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using PayTrakWeb.Business.Dtos.Utilities;
using PayTrakWeb.Data.Models.Utilities;

namespace PayTrakWeb.Business.Services.Utilities;

internal static class PaySheetReportExecutionHelpers
{
    public static IReadOnlyDictionary<string, object?> BuildParameters(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        string employeeCodesCsv)
    {
        var parameters = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);

        switch (definition.Key)
        {
            case "COMPONENT_MASTER":
                parameters["@PayGroupId"] = context.PayGroupId;
                break;
            case "RENT_DECLARATION":
            case "RENT_PROOF":
                parameters["@Empcode"] = employeeCodesCsv;
                parameters["@Paygroupid"] = context.PayGroupId;
                parameters["@YEAR"] = context.WageYear.ToString();
                parameters["@DeclProof"] = definition.DeclProof ?? string.Empty;
                break;
            case "TAX_DECLARATION":
            case "TAX_PROOF":
            case "EMPLOYEE_MASTER_DETAILS":
            case "FIXED_SALARY_DETAILS":
                parameters["@PayGroupId"] = context.PayGroupId;
                parameters["@EmpCode"] = employeeCodesCsv;
                break;
            case "IT_DEDUCTED":
                parameters["@PayGroupId"] = context.PayGroupId;
                parameters["@EmpCode"] = employeeCodesCsv;
                parameters["@year"] = context.WageYear.ToString();
                break;
            case "BANK_DETAIL":
                parameters["@PayGroupId"] = context.PayGroupId;
                parameters["@year"] = context.WageYear.ToString();
                parameters["@month"] = context.MonthCode;
                break;
            case "PT_LOCATION_STATEWISE":
                parameters["@PayGroupId"] = context.PayGroupId;
                parameters["@EmpCode"] = employeeCodesCsv;
                parameters["@year"] = context.WageYear.ToString();
                parameters["@month"] = context.MonthCode;
                parameters["@Location"] = context.PtLocation ?? string.Empty;
                break;
            default:
                parameters["@PayGroupId"] = context.PayGroupId;
                parameters["@EmpCode"] = employeeCodesCsv;
                parameters["@year"] = context.WageYear.ToString();
                parameters["@month"] = context.MonthCode;
                break;
        }

        return parameters;
    }

    public static PaySheetGridResult ToGrid(PaySheetReportDataRecord data)
    {
        var table = data.Tables.FirstOrDefault();
        if (table is null)
        {
            return new PaySheetGridResult();
        }

        return new PaySheetGridResult
        {
            Columns = VisibleColumns(table),
            Rows = VisibleRows(table)
        };
    }

    public static PaySheetGeneratedFile ToSingleSheetWorkbook(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        PaySheetReportDataRecord data)
    {
        var workbook = new XSSFWorkbook();
        var sheet = workbook.CreateSheet(SanitizeSheetName(definition.LegacyLabel));
        var rowIndex = WriteTitleRows(sheet, context, definition, includeCompanyPrefix: false);

        var table = data.Tables.FirstOrDefault() ?? new PaySheetReportTableRecord();
        WriteTable(sheet, table, rowIndex);
        AutoSize(sheet, VisibleColumns(table).Count);

        return BuildWorkbookFile(workbook, BuildBaseFileName(context, definition));
    }

    public static PaySheetGeneratedFile ToMultiSheetWorkbook(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        PaySheetReportDataRecord data)
    {
        var workbook = new XSSFWorkbook();
        var added = 0;

        foreach (var table in data.Tables.Where(table => table.Rows.Count > 0))
        {
            var sheetName = ResolveSheetName(table, definition.LegacyLabel, added);
            var sheet = workbook.CreateSheet(SanitizeSheetName(sheetName));
            var rowIndex = WriteTitleRows(sheet, context, definition, includeCompanyPrefix: true);
            WriteTable(sheet, table, rowIndex);
            AutoSize(sheet, VisibleColumns(table).Count);
            added++;
        }

        if (added == 0)
        {
            var sheet = workbook.CreateSheet(SanitizeSheetName(definition.LegacyLabel));
            sheet.CreateRow(0).CreateCell(0).SetCellValue("No Records");
        }

        return BuildWorkbookFile(workbook, BuildBaseFileName(context, definition));
    }

    public static PaySheetGeneratedFile ToCsv(
        PaySheetReportDefinition definition,
        PaySheetExecutionContext context,
        PaySheetReportDataRecord data)
    {
        var builder = new StringBuilder();
        builder.Append("COMPANY NAME :").AppendLine(context.PayGroupDescription);
        builder.Append(definition.LegacyLabel)
            .Append(" REPORT FOR THE MONTH : ")
            .Append(context.MonthCode)
            .Append('-')
            .AppendLine(context.WageYear.ToString());

        foreach (var table in data.Tables)
        {
            AppendCsvTable(builder, table);
            builder.AppendLine();
        }

        return new PaySheetGeneratedFile
        {
            FileName = $"{BuildBaseFileName(context, definition)}.csv",
            ContentType = "text/csv",
            Content = Encoding.UTF8.GetBytes(builder.ToString())
        };
    }

    private static int WriteTitleRows(
        ISheet sheet,
        PaySheetExecutionContext context,
        PaySheetReportDefinition definition,
        bool includeCompanyPrefix)
    {
        var rowIndex = 0;
        sheet.CreateRow(rowIndex++).CreateCell(0).SetCellValue(includeCompanyPrefix
            ? $"COMPANY NAME :{context.PayGroupDescription}"
            : context.PayGroupDescription);

        sheet.CreateRow(rowIndex++).CreateCell(0).SetCellValue(
            $"{definition.LegacyLabel} REPORT FOR THE MONTH : {context.MonthCode}-{context.WageYear}");

        rowIndex++;
        return rowIndex;
    }

    private static void WriteTable(ISheet sheet, PaySheetReportTableRecord table, int rowIndex)
    {
        var columns = VisibleColumns(table);
        var header = sheet.CreateRow(rowIndex++);
        for (var index = 0; index < columns.Count; index++)
        {
            header.CreateCell(index).SetCellValue(columns[index]);
        }

        foreach (var row in VisibleRows(table))
        {
            var sheetRow = sheet.CreateRow(rowIndex++);
            for (var index = 0; index < columns.Count; index++)
            {
                var column = columns[index];
                sheetRow.CreateCell(index).SetCellValue(row.TryGetValue(column, out var value) ? value : string.Empty);
            }
        }
    }

    private static void AppendCsvTable(StringBuilder builder, PaySheetReportTableRecord table)
    {
        var columns = VisibleColumns(table);
        builder.AppendLine(string.Join(",", columns.Select(EscapeCsv)));
        foreach (var row in VisibleRows(table))
        {
            builder.AppendLine(string.Join(",", columns.Select(column =>
                EscapeCsv(row.TryGetValue(column, out var value) ? value : string.Empty))));
        }
    }

    private static IReadOnlyList<string> VisibleColumns(PaySheetReportTableRecord table)
    {
        return table.Columns
            .Where(column => !string.Equals(column, "TableName", StringComparison.OrdinalIgnoreCase))
            .Where(column => !string.Equals(column, "TABLENAME", StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    private static IReadOnlyList<IReadOnlyDictionary<string, string>> VisibleRows(PaySheetReportTableRecord table)
    {
        var columns = VisibleColumns(table);
        return table.Rows
            .Select(row => columns.ToDictionary(
                column => column,
                column => row.TryGetValue(column, out var value) ? value : string.Empty,
                StringComparer.OrdinalIgnoreCase))
            .Cast<IReadOnlyDictionary<string, string>>()
            .ToList();
    }

    private static string ResolveSheetName(PaySheetReportTableRecord table, string fallback, int index)
    {
        var firstRow = table.Rows.FirstOrDefault();
        if (firstRow is not null
            && (firstRow.TryGetValue("TableName", out var tableName)
                || firstRow.TryGetValue("TABLENAME", out tableName))
            && !string.IsNullOrWhiteSpace(tableName))
        {
            return tableName;
        }

        return index == 0 ? fallback : $"{fallback} {index + 1}";
    }

    private static PaySheetGeneratedFile BuildWorkbookFile(IWorkbook workbook, string baseFileName)
    {
        using var stream = new MemoryStream();
        workbook.Write(stream, leaveOpen: true);
        return new PaySheetGeneratedFile
        {
            FileName = $"{baseFileName}.xlsx",
            ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            Content = stream.ToArray()
        };
    }

    private static string BuildBaseFileName(PaySheetExecutionContext context, PaySheetReportDefinition definition)
    {
        var report = definition.Key.ToLowerInvariant();
        var payGroup = string.IsNullOrWhiteSpace(context.PayGroupCode) ? context.PayGroupId.ToString() : context.PayGroupCode;
        return $"pay_sheet_{report}_{payGroup}_{context.WageYear}_{context.WageMonth:00}_{DateTime.Now:yyyyMMddHHmmss}";
    }

    private static void AutoSize(ISheet sheet, int count)
    {
        for (var index = 0; index < count; index++)
        {
            try
            {
                sheet.AutoSizeColumn(index);
            }
            catch
            {
                sheet.SetColumnWidth(index, 18 * 256);
            }
        }
    }

    private static string SanitizeSheetName(string value)
    {
        var invalid = new[] { ':', '\\', '/', '?', '*', '[', ']' };
        var safe = new string((value ?? "Sheet").Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray()).Trim();
        if (string.IsNullOrWhiteSpace(safe))
        {
            safe = "Sheet";
        }

        return safe.Length > 31 ? safe[..31] : safe;
    }

    private static string EscapeCsv(string value)
    {
        var normalized = value ?? string.Empty;
        return normalized.Contains(',') || normalized.Contains('"') || normalized.Contains('\n')
            ? $"\"{normalized.Replace("\"", "\"\"")}\""
            : normalized;
    }
}
