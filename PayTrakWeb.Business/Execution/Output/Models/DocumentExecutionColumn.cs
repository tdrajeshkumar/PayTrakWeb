namespace PayTrakWeb.Business.Execution.Output.Models;

public sealed class DocumentExecutionColumn
{
    public string Key { get; init; } = string.Empty;

    public string HeaderText { get; init; } = string.Empty;

    public int DisplayOrder { get; init; }
}
