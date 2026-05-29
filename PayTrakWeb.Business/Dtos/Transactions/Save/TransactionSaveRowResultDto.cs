namespace PayTrakWeb.Business.Dtos.Transactions.Save;

public sealed class TransactionSaveRowResultDto
{
    public string RowId { get; set; } = string.Empty;

    public string EmployeeCode { get; set; } = string.Empty;

    public bool Success { get; set; }

    public List<string> Errors { get; set; } = [];
}
