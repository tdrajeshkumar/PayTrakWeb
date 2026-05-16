using PayTrakWeb.Business.Dtos.Transactions.Components;

namespace PayTrakWeb.Business.Dtos.Transactions.Grid;

public sealed class TransactionRetrievalResultDto
{
    public string ModuleKey { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public List<TransactionComponentDto> Components { get; set; } = [];

    public List<TransactionGridRawRowDto> Rows { get; set; } = [];
}
