using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IExcelWorkbookParser
{
    Task<ImportWorkbookResult> ParseAsync(Stream stream, CancellationToken cancellationToken = default);

    Task<ImportWorkbookResult> ParseWorksheetAsync(Stream stream, string sheetName, CancellationToken cancellationToken = default);
}
