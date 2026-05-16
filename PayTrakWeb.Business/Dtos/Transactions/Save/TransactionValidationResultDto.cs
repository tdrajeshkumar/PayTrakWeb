namespace PayTrakWeb.Business.Dtos.Transactions.Save;

public sealed class TransactionValidationResultDto
{
    public string RowId { get; set; } = string.Empty;

    public string ColumnKey { get; set; } = string.Empty;

    public string ErrorMessage { get; set; } = string.Empty;
}
