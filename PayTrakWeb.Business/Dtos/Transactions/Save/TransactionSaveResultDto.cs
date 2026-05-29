namespace PayTrakWeb.Business.Dtos.Transactions.Save;

public sealed class TransactionSaveResultDto
{
    public bool Success { get; set; }

    public int SavedRows { get; set; }

    public List<TransactionSaveRowResultDto> RowResults { get; set; } = [];

    public List<TransactionValidationResultDto> ValidationErrors { get; set; } = [];

    public string Message { get; set; } = string.Empty;
}
