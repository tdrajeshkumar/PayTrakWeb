using PayTrakWeb.Business.Imports.Models;

namespace PayTrakWeb.Business.Imports.Abstractions;

public interface IWorkbookMetadataReader
{
    Task<WorkbookMetadata> ReadAsync(string fileName, Stream stream, CancellationToken cancellationToken = default);
}
