using PayTrakWeb.Business.Dtos.Transactions.Grid;

namespace PayTrakWeb.Business.Dtos.Transactions;

public sealed class TransactionImportPreviewResultDto
{
    public TransactionGridResultDto Grid { get; set; } = new();

    public List<string> Messages { get; set; } = [];
}
