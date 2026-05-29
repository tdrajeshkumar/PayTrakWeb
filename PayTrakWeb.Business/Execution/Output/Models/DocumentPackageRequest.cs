namespace PayTrakWeb.Business.Execution.Output.Models;

public sealed class DocumentPackageRequest
{
    public string PackageFileName { get; init; } = "documents.zip";

    public IReadOnlyList<DocumentExecutionResult> Items { get; init; } = [];
}
