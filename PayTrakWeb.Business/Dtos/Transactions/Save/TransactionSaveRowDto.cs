namespace PayTrakWeb.Business.Dtos.Transactions.Save;

public sealed class TransactionSaveRowDto
{
    public string RowId { get; set; } = string.Empty;

    public string EmployeeCode { get; set; } = string.Empty;

    public int PayGroupId { get; set; }

    public DateTime WageDateFrom { get; set; }

    public DateTime WageDateTo { get; set; }

    public string? RowVersion { get; set; }

    public DateTime? LastModifiedOn { get; set; }

    public List<TransactionSaveCellDto> Cells { get; set; } = [];
}
