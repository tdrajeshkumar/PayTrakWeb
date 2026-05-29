using Microsoft.Extensions.Options;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Configuration;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class NpoiWorkbookMetadataReader : IWorkbookMetadataReader
{
    private readonly ImportProcessingOptions _options;

    public NpoiWorkbookMetadataReader(IOptions<ImportProcessingOptions> options)
    {
        _options = options.Value;
    }

    public Task<WorkbookMetadata> ReadAsync(string fileName, Stream stream, CancellationToken cancellationToken = default)
    {
        if (stream is null || !stream.CanRead)
        {
            throw new AppException("Workbook stream is not readable.");
        }

        try
        {
            using var workbook = new XSSFWorkbook(stream);
            var sheets = new List<WorkbookSheetMetadata>();

            for (var sheetIndex = 0; sheetIndex < workbook.NumberOfSheets; sheetIndex++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var sheet = workbook.GetSheetAt(sheetIndex);
                if (sheet is null)
                {
                    continue;
                }

                var headerRow = sheet.GetRow(sheet.FirstRowNum);
                var headers = new List<string>();
                if (headerRow is not null)
                {
                    for (var columnIndex = 0; columnIndex < headerRow.LastCellNum; columnIndex++)
                    {
                        headers.Add((headerRow.GetCell(columnIndex)?.ToString() ?? string.Empty).Trim());
                    }
                }

                var previewRows = new List<IReadOnlyDictionary<string, string>>();
                var dataRowCount = 0;

                for (var rowIndex = sheet.FirstRowNum + 1; rowIndex <= sheet.LastRowNum; rowIndex++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    var row = sheet.GetRow(rowIndex);
                    if (row is null)
                    {
                        continue;
                    }

                    var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    var hasValue = false;

                    for (var columnIndex = 0; columnIndex < headers.Count; columnIndex++)
                    {
                        var header = headers[columnIndex];
                        if (string.IsNullOrWhiteSpace(header))
                        {
                            continue;
                        }

                        var value = ConvertToDisplayValue(row.GetCell(columnIndex));
                        if (!string.IsNullOrWhiteSpace(value))
                        {
                            hasValue = true;
                        }

                        values[header] = value;
                    }

                    if (!hasValue)
                    {
                        continue;
                    }

                    dataRowCount++;
                    if (previewRows.Count < 3)
                    {
                        previewRows.Add(values);
                    }

                    if (dataRowCount > _options.MaxImportRows)
                    {
                        throw new AppException($"Worksheet '{sheet.SheetName}' exceeds the maximum supported row count of {_options.MaxImportRows}.");
                    }
                }

                sheets.Add(new WorkbookSheetMetadata
                {
                    SheetName = sheet.SheetName.Trim(),
                    Headers = headers,
                    RowCount = dataRowCount,
                    PreviewRows = previewRows
                });
            }

            if (sheets.Count == 0)
            {
                throw new AppException("The uploaded workbook does not contain any worksheets.");
            }

            return Task.FromResult(new WorkbookMetadata
            {
                FileName = fileName,
                SourcePath = fileName,
                Sheets = sheets
            });
        }
        catch (AppException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppException("Unable to read workbook metadata.", ex);
        }
    }

    private static string ConvertToDisplayValue(ICell? cell)
    {
        if (cell is null)
        {
            return string.Empty;
        }

        return cell.CellType switch
        {
            CellType.Numeric when DateUtil.IsCellDateFormatted(cell) => string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:yyyy-MM-dd}", cell.DateCellValue),
            CellType.Numeric => Convert.ToDecimal(cell.NumericCellValue).ToString(System.Globalization.CultureInfo.InvariantCulture),
            CellType.Boolean => cell.BooleanCellValue ? "true" : "false",
            CellType.Formula when cell.CachedFormulaResultType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell) => string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:yyyy-MM-dd}", cell.DateCellValue),
            CellType.Formula when cell.CachedFormulaResultType == CellType.Numeric => Convert.ToDecimal(cell.NumericCellValue).ToString(System.Globalization.CultureInfo.InvariantCulture),
            CellType.Formula when cell.CachedFormulaResultType == CellType.Boolean => cell.BooleanCellValue ? "true" : "false",
            _ => cell.ToString()?.Trim() ?? string.Empty
        };
    }
}
