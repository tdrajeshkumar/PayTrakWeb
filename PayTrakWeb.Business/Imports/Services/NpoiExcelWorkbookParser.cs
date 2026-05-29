using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Microsoft.Extensions.Options;
using PayTrakWeb.Business.Imports.Abstractions;
using PayTrakWeb.Business.Imports.Models;
using PayTrakWeb.Common.Configuration;
using PayTrakWeb.Common.Exceptions;

namespace PayTrakWeb.Business.Imports.Services;

public sealed class NpoiExcelWorkbookParser : IExcelWorkbookParser
{
    private readonly ImportProcessingOptions _options;

    public NpoiExcelWorkbookParser(IOptions<ImportProcessingOptions> options)
    {
        _options = options.Value;
    }

    public Task<ImportWorkbookResult> ParseAsync(Stream stream, CancellationToken cancellationToken = default)
    {
        return ParseInternalAsync(stream, null, cancellationToken);
    }

    public Task<ImportWorkbookResult> ParseWorksheetAsync(Stream stream, string sheetName, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sheetName))
        {
            throw new AppException("Worksheet name is required to parse a specific import sheet.");
        }

        return ParseInternalAsync(stream, sheetName.Trim(), cancellationToken);
    }

    private Task<ImportWorkbookResult> ParseInternalAsync(Stream stream, string? sheetName, CancellationToken cancellationToken)
    {
        if (stream is null || !stream.CanRead)
        {
            throw new AppException("Import file stream is not readable.");
        }

        try
        {
            using var workbook = new XSSFWorkbook(stream);
            ISheet? sheet = null;
            if (!string.IsNullOrWhiteSpace(sheetName))
            {
                sheet = workbook.GetSheet(sheetName);
                if (sheet is null)
                {
                    throw new AppException($"The workbook does not contain worksheet '{sheetName}'.");
                }
            }
            else
            {
                sheet = workbook.NumberOfSheets > 0 ? workbook.GetSheetAt(0) : null;
            }

            if (sheet is null)
            {
                throw new AppException("The uploaded workbook does not contain any worksheets.");
            }

            var headerRow = sheet.GetRow(sheet.FirstRowNum);
            if (headerRow is null)
            {
                throw new AppException("The uploaded worksheet does not contain a header row.");
            }

            var headers = new List<string>();
            for (var columnIndex = 0; columnIndex < headerRow.LastCellNum; columnIndex++)
            {
                headers.Add((headerRow.GetCell(columnIndex)?.ToString() ?? string.Empty).Trim());
            }

            var rows = new List<Dictionary<string, object?>>();
            for (var rowIndex = sheet.FirstRowNum + 1; rowIndex <= sheet.LastRowNum; rowIndex++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var row = sheet.GetRow(rowIndex);
                if (row is null)
                {
                    continue;
                }

                var values = new Dictionary<string, object?>(headers.Count, StringComparer.OrdinalIgnoreCase);
                var hasValue = false;
                for (var columnIndex = 0; columnIndex < headers.Count; columnIndex++)
                {
                    var header = headers[columnIndex];
                    if (string.IsNullOrWhiteSpace(header))
                    {
                        continue;
                    }

                    var value = GetCellValue(row.GetCell(columnIndex));
                    if (value is not null && !string.IsNullOrWhiteSpace(Convert.ToString(value)))
                    {
                        hasValue = true;
                    }

                    values[header] = value;
                }

                if (!hasValue)
                {
                    continue;
                }

                rows.Add(values);
                if (rows.Count > _options.MaxImportRows)
                {
                    throw new AppException($"The uploaded workbook exceeds the maximum supported row count of {_options.MaxImportRows}.");
                }
            }

            return Task.FromResult(new ImportWorkbookResult
            {
                WorksheetName = sheet.SheetName,
                Headers = headers,
                Rows = rows
            });
        }
        catch (AppException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new AppException("Unable to parse the uploaded workbook.", ex);
        }
    }

    private static object? GetCellValue(ICell? cell)
    {
        if (cell is null)
        {
            return null;
        }

        return cell.CellType switch
        {
            CellType.Numeric when DateUtil.IsCellDateFormatted(cell) => cell.DateCellValue,
            CellType.Numeric => Convert.ToDecimal(cell.NumericCellValue),
            CellType.Boolean => cell.BooleanCellValue,
            CellType.Formula => cell.CachedFormulaResultType switch
            {
                CellType.Numeric => Convert.ToDecimal(cell.NumericCellValue),
                CellType.Boolean => cell.BooleanCellValue,
                _ => cell.ToString()?.Trim()
            },
            _ => cell.ToString()?.Trim()
        };
    }
}
